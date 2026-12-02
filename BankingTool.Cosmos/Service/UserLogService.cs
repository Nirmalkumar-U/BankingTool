using BankingTool.Cosmos.Models;
using Microsoft.Azure.Cosmos;

namespace BankingTool.Cosmos.Service
{
    public class UserLogService(CosmosClient cosmosClient, IConfiguration configuration)
    {
        private readonly CosmosClient _cosmosClient = cosmosClient;
        private readonly string _databaseName = configuration["CosmosDb:DatabaseName"]
                ?? throw new InvalidOperationException("CosmosDb:DatabaseName is not configured.");
        private readonly string _containerName = configuration["CosmosDb:UserLogContainerName"]
                ?? throw new InvalidOperationException("CosmosDb:UserLogContainerName is not configured.");
        private readonly SemaphoreSlim _containerLock = new(1, 1);
        private Container? _container;

        public Container Container => _container ?? throw new InvalidOperationException("The Cosmos container has not been initialized.");

        private async Task<Container> GetContainerAsync()
        {
            if (_container is not null)
            {
                return _container;
            }

            await _containerLock.WaitAsync();

            try
            {
                if (_container is null)
                {
                    var database = await _cosmosClient
                        .CreateDatabaseIfNotExistsAsync(_databaseName);

                    var container = await database.Database
                        .CreateContainerIfNotExistsAsync(
                            id: _containerName,
                            partitionKeyPath: "/userId");

                    _container = container.Container;
                }

                return _container;
            }
            finally
            {
                _containerLock.Release();
            }
        }

        public async Task<UserLog> LogUserLoginAsync(int userId, string userName)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(userName);

            var container = await GetContainerAsync();
            var userLog = new UserLog
            {
                UserId = userId,
                UserName = userName.Trim(),
                LoginDateTime = DateTime.UtcNow,
                IsLoggedOut = false
            };

            await container.CreateItemAsync(
                userLog,
                new PartitionKey(userLog.UserId));

            return userLog;
        }

        public async Task<UserLog?> LogUserLogoutAsync(string logId, int userId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(logId);

            var container = await GetContainerAsync();

            try
            {
                var response = await container.ReadItemAsync<UserLog>(
                    logId,
                    new PartitionKey(userId));

                var userLog = response.Resource;
                userLog.LogOutDateTime = DateTime.UtcNow;
                userLog.IsLoggedOut = true;

                var replaceResponse = await container.ReplaceItemAsync(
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
            var container = await GetContainerAsync();
            var query = new QueryDefinition(
                "SELECT * FROM c WHERE c.userId = @userId")
                .WithParameter("@userId", userId);

            var iterator = container.GetItemQueryIterator<UserLog>(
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
