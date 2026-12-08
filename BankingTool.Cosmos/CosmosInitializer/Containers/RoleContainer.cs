using Microsoft.Azure.Cosmos;

namespace FinPilot.Api.CosmosInitializer.Containers
{
    public class RoleContainer : ICosmosContainers
    {
        public async Task CreateContainer(DatabaseResponse databaseResponse, IConfiguration configuration, ILogger<CosmosInitializer> logger, CancellationToken cancellationToken)
        {
            logger.LogInformation("Starting creation of Role container.");

            var roleContainerName = configuration["FinPilotCosmosDb:RoleContainerName"]
                ?? throw new InvalidOperationException("FinPilotCosmosDb:RoleContainerName is not configured.");
            await databaseResponse.Database.CreateContainerIfNotExistsAsync(
                id: roleContainerName,
                partitionKeyPath: "/id",
                cancellationToken: cancellationToken);

            logger.LogInformation("Role container created successfully.");
        }
    }
}
