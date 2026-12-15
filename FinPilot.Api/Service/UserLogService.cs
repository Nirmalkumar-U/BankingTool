using FinPilot.Library.CosmosModel;
using Microsoft.Azure.Cosmos;

namespace FinPilot.Api.Service
{
    public class UserLogService
    {
        private readonly Container _container;

        public UserLogService(CosmosClient cosmosClient, IConfiguration configuration)
        {
            var databaseName = configuration["FinPilotCosmosDb:DatabaseName"]
                ?? throw new InvalidOperationException("FinPilotCosmosDb:DatabaseName is not configured.");
            var containerName = configuration["FinPilotCosmosDb:UserLogContainerName"]
                ?? throw new InvalidOperationException("FinPilotCosmosDb:UserLogContainerName is not configured.");

            _container = cosmosClient
                .GetDatabase(databaseName)
                .GetContainer(containerName);
        }

        public Container Container => _container;


        public async Task<UserLog> LogUserLoginAsync(int userId, string userName)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(userName);

            var userLog = new UserLog
            {
                UserId = userId,
                UserName = userName.Trim(),
                LoginDateTime = DateTime.UtcNow,
                IsLoggedOut = false
            };

            await _container.CreateItemAsync(
                userLog,
                new PartitionKey(userLog.UserId));

            return userLog;
        }

        public async Task<UserLog?> LogUserLogoutAsync(string logId, int userId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(logId);

            try
            {
                var response = await _container.ReadItemAsync<UserLog>(
                    logId,
                    new PartitionKey(userId));

                var userLog = response.Resource;
                userLog.LogOutDateTime = DateTime.UtcNow;
                userLog.IsLoggedOut = true;

                var replaceResponse = await _container.ReplaceItemAsync(
                    userLog,
                    userLog.Id,
                    new PartitionKey(userId));

                return replaceResponse.Resource;
            }
            catch (CosmosException exception)
                when (exception.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
        }

        public async Task<List<UserLog>> GetUserLogsAsync(int userId)
        {
            var query = new QueryDefinition(
                "SELECT * FROM c WHERE c.userId = @userId")
                .WithParameter("@userId", userId);

            var iterator = _container.GetItemQueryIterator<UserLog>(
                query,
                requestOptions: new QueryRequestOptions
                {
                    PartitionKey = new PartitionKey(userId)
                });

            var result = new List<UserLog>();

            while (iterator.HasMoreResults)
            {
                var response = await iterator.ReadNextAsync();
                result.AddRange(response);
            }

            return result;
        }
    }
}
