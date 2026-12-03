using Microsoft.Azure.Cosmos;

namespace FinPilot.Api.Service
{
    public class CosmosInitializer(
        CosmosClient cosmosClient,
        IConfiguration configuration,
        ILogger<CosmosInitializer> logger) : IHostedService
    {
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            var databaseName = configuration["FinPilotCosmosDb:DatabaseName"]
                ?? throw new InvalidOperationException("FinPilotCosmosDb:DatabaseName is not configured.");
            var userLogContainerName = configuration["FinPilotCosmosDb:UserLogContainerName"]
                ?? throw new InvalidOperationException("FinPilotCosmosDb:UserLogContainerName is not configured.");
            var creditCardLogContainerName = configuration["FinPilotCosmosDb:CreditCardLogContainerName"]
                ?? throw new InvalidOperationException("FinPilotCosmosDb:CreditCardLogContainerName is not configured.");

            logger.LogInformation("Checking Cosmos DB database '{DatabaseName}'.", databaseName);

            var databaseResponse = await cosmosClient
                .CreateDatabaseIfNotExistsAsync(databaseName, cancellationToken: cancellationToken);

            await databaseResponse.Database.CreateContainerIfNotExistsAsync(
                id: userLogContainerName,
                partitionKeyPath: "/userId",
                cancellationToken: cancellationToken);

            await databaseResponse.Database.CreateContainerIfNotExistsAsync(
                id: creditCardLogContainerName,
                partitionKeyPath: "/cardNumber",
                cancellationToken: cancellationToken);

            logger.LogInformation(
                "Cosmos DB database '{DatabaseName}' and containers '{UserContainer}', '{CardContainer}' are ready.",
                databaseName,
                userLogContainerName,
                creditCardLogContainerName);
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
