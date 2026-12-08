using FinPilot.Api.CosmosInitializer.Containers;
using Microsoft.Azure.Cosmos;

namespace FinPilot.Api.CosmosInitializer
{
    public class CosmosInitializer(
        CosmosClient cosmosClient,
        IConfiguration configuration,
        ILogger<CosmosInitializer> logger) : IHostedService
    {
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation("Starting Cosmos DB initialization.");

            var databaseResponse = await new CosmosDatabase().CreateDatabase(cosmosClient, configuration, logger, cancellationToken);

            await new UserLogContainer().CreateContainer(databaseResponse, configuration, logger, cancellationToken);
            await new CreditCardLogContainer().CreateContainer(databaseResponse, configuration, logger, cancellationToken);
            await new UsersContainer().CreateContainer(databaseResponse, configuration, logger, cancellationToken);
            await new StateContainer().CreateContainer(databaseResponse, configuration, logger, cancellationToken);
            await new CityContainer().CreateContainer(databaseResponse, configuration, logger, cancellationToken);
            await new RoleContainer().CreateContainer(databaseResponse, configuration, logger, cancellationToken);
            await new UserRoleContainer().CreateContainer(databaseResponse, configuration, logger, cancellationToken);

            logger.LogInformation("All Cosmos DB containers initialized.");
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
