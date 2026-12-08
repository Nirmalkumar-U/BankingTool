using Microsoft.Azure.Cosmos;

namespace FinPilot.Api.CosmosInitializer.Containers
{
    public class CreditCardLogContainer : ICosmosContainers
    {
        public async Task CreateContainer(DatabaseResponse databaseResponse, IConfiguration configuration, ILogger<CosmosInitializer> logger, CancellationToken cancellationToken)
        {
            logger.LogInformation("Starting creation of CreditCardLog container.");

            var creditCardLogContainerName = configuration["FinPilotCosmosDb:CreditCardLogContainerName"]
                ?? throw new InvalidOperationException("FinPilotCosmosDb:CreditCardLogContainerName is not configured.");

            await databaseResponse.Database.CreateContainerIfNotExistsAsync(
                id: creditCardLogContainerName,
                partitionKeyPath: "/cardNumber",
                cancellationToken: cancellationToken);

            logger.LogInformation("CreditCardLog container created successfully.");
        }
    }
}
