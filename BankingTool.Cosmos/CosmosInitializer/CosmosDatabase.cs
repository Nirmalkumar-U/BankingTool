using Microsoft.Azure.Cosmos;

namespace FinPilot.Api.CosmosInitializer
{
    public class CosmosDatabase
    {
        public async Task<DatabaseResponse> CreateDatabase(CosmosClient cosmosClient, IConfiguration configuration, ILogger<CosmosInitializer> logger, CancellationToken cancellationToken)
        {
            logger.LogInformation("Starting creation of Cosmos database.");

            var databaseName = configuration["FinPilotCosmosDb:DatabaseName"]
                ?? throw new InvalidOperationException("FinPilotCosmosDb:DatabaseName is not configured.");

            var databaseResponse = await cosmosClient
                .CreateDatabaseIfNotExistsAsync(databaseName, cancellationToken: cancellationToken);

            logger.LogInformation("Cosmos database created successfully.");

            return databaseResponse;
        }
    }
}
