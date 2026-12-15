using Microsoft.Azure.Cosmos;

namespace FinPilot.Api.CosmosInitializer.Containers
{
    public class UserLogContainer : ICosmosContainers
    {
        public async Task CreateContainer(DatabaseResponse databaseResponse, IConfiguration configuration,
                ILogger<CosmosInitializer> logger, CancellationToken cancellationToken)
        {
            logger.LogInformation("Starting creation of UserLog container.");

            var userLogContainerName = configuration["FinPilotCosmosDb:UserLogContainerName"]
                ?? throw new InvalidOperationException("FinPilotCosmosDb:UserLogContainerName is not configured.");

            await databaseResponse.Database.CreateContainerIfNotExistsAsync(
                id: userLogContainerName,
                partitionKeyPath: "/userId",
                cancellationToken: cancellationToken);

            logger.LogInformation("UserLog container created successfully.");
        }
    }
}
