using Microsoft.Azure.Cosmos;

namespace FinPilot.Api.CosmosInitializer.Containers
{
    public class StateContainer : ICosmosContainers
    {
        public async Task CreateContainer(DatabaseResponse databaseResponse, IConfiguration configuration, ILogger<CosmosInitializer> logger, CancellationToken cancellationToken)
        {
            logger.LogInformation("Starting creation of State container.");

            var stateContainerName = configuration["FinPilotCosmosDb:StateContainerName"]
                ?? throw new InvalidOperationException("FinPilotCosmosDb:StateContainerName is not configured.");
            await databaseResponse.Database.CreateContainerIfNotExistsAsync(
                id: stateContainerName,
                partitionKeyPath: "/id",
                cancellationToken: cancellationToken);

            logger.LogInformation("State container created successfully.");
        }
    }
}
