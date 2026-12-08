using Microsoft.Azure.Cosmos;

namespace FinPilot.Api.CosmosInitializer.Containers
{
    public interface ICosmosContainers
    {
        Task CreateContainer(DatabaseResponse databaseResponse, IConfiguration configuration, ILogger<CosmosInitializer> logger, CancellationToken cancellationToken);
    }
}
