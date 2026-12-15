using Microsoft.Azure.Cosmos;

namespace FinPilot.Api.CosmosInitializer.Containers
{
    public class CityContainer : ICosmosContainers
    {
        public async Task CreateContainer(DatabaseResponse databaseResponse, IConfiguration configuration, ILogger<CosmosInitializer> logger, CancellationToken cancellationToken)
        {
            logger.LogInformation("Starting creation of City container.");

            var cityContainerName = configuration["FinPilotCosmosDb:CityContainerName"]
                ?? throw new InvalidOperationException("FinPilotCosmosDb:CityContainerName is not configured.");
            await databaseResponse.Database.CreateContainerIfNotExistsAsync(
                id: cityContainerName,
                partitionKeyPath: "/id",
                cancellationToken: cancellationToken);

            logger.LogInformation("City container created successfully.");
        }
    }
}
