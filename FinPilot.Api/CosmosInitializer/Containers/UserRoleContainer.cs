using Microsoft.Azure.Cosmos;

namespace FinPilot.Api.CosmosInitializer.Containers
{
    public class UserRoleContainer : ICosmosContainers
    {
        public async Task CreateContainer(DatabaseResponse databaseResponse, IConfiguration configuration, ILogger<CosmosInitializer> logger, CancellationToken cancellationToken)
        {
            logger.LogInformation("Starting creation of UserRole container.");

            var userRoleContainerName = configuration["FinPilotCosmosDb:UserRoleContainerName"]
                ?? throw new InvalidOperationException("FinPilotCosmosDb:UserRoleContainerName is not configured.");
            await databaseResponse.Database.CreateContainerIfNotExistsAsync(
                id: userRoleContainerName,
                partitionKeyPath: "/id",
                cancellationToken: cancellationToken);

            logger.LogInformation("UserRole container created successfully.");
        }
    }
}
