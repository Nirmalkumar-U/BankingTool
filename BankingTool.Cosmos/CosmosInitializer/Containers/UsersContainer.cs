using Microsoft.Azure.Cosmos;

namespace FinPilot.Api.CosmosInitializer.Containers
{
    public class UsersContainer : ICosmosContainers
    {
        public async Task CreateContainer(DatabaseResponse databaseResponse, IConfiguration configuration, ILogger<CosmosInitializer> logger, CancellationToken cancellationToken)
        {
            logger.LogInformation("Starting creation of Users container.");

            var usersContainerName = configuration["FinPilotCosmosDb:UsersContainerName"]
                ?? throw new InvalidOperationException("FinPilotCosmosDb:UsersContainerName is not configured.");
            await databaseResponse.Database.CreateContainerIfNotExistsAsync(
                id: usersContainerName,
                partitionKeyPath: "/id",
                cancellationToken: cancellationToken);

            logger.LogInformation("Users container created successfully.");
        }
    }
}
