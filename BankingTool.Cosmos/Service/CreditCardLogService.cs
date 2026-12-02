using BankingTool.Cosmos.Models;
using Microsoft.Azure.Cosmos;

namespace BankingTool.Cosmos.Service
{
    public class CreditCardLogService(CosmosClient cosmosClient, IConfiguration configuration)
    {
        private readonly CosmosClient _cosmosClient = cosmosClient;
        private readonly string _databaseName = configuration["CosmosDb:DatabaseName"]
            ?? throw new InvalidOperationException("CosmosDb:DatabaseName is not configured.");
        private readonly string _containerName = configuration["CosmosDb:CreditCardLogContainerName"]
            ?? throw new InvalidOperationException("CosmosDb:CreditCardLogContainerName is not configured.");
        private readonly SemaphoreSlim _containerLock = new(1, 1);
        private Container? _container;

        private async Task<Container> GetContainerAsync()
        {
            if (_container is not null)
            {
                return _container;
            }

            await _containerLock.WaitAsync();

            try
            {
                if (_container is null)
                {
                    var database = await _cosmosClient
                        .CreateDatabaseIfNotExistsAsync(_databaseName);

                    var response = await database.Database
                        .CreateContainerIfNotExistsAsync(
                            id: _containerName,
                            partitionKeyPath: "/cardNumber");

                    _container = response.Container;
                }

                return _container;
            }
            finally
            {
                _containerLock.Release();
            }
        }

        public async Task<CreditCardLog> CreateAsync(CreditCardLog log)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(log.CardNumber);
            ArgumentException.ThrowIfNullOrWhiteSpace(log.PaymentType);

            log.CardNumber = log.CardNumber.Trim();
            log.MerchantName = log.MerchantName.Trim();
            log.Description = log.Description.Trim();
            log.PaymentDate = log.PaymentDate == default
                ? DateTime.UtcNow
                : log.PaymentDate;
            log.IsDeleted = false;

            var container = await GetContainerAsync();
            var response = await container.CreateItemAsync(
                log,
                new PartitionKey(log.CardNumber));

            return response.Resource;
        }

        public async Task<List<CreditCardLog>> GetByCardAsync(string cardNumber)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(cardNumber);

            var container = await GetContainerAsync();
            var query = new QueryDefinition(
                "SELECT * FROM c WHERE c.cardNumber = @cardNumber AND c.isDeleted = false")
                .WithParameter("@cardNumber", cardNumber.Trim());

            var iterator = container.GetItemQueryIterator<CreditCardLog>(
                query,
                requestOptions: new QueryRequestOptions
                {
                    PartitionKey = new PartitionKey(cardNumber.Trim())
                });

            var result = new List<CreditCardLog>();

            while (iterator.HasMoreResults)
            {
                var response = await iterator.ReadNextAsync();
                result.AddRange(response);
            }

            return result;
        }

        public async Task<CreditCardLog?> SoftDeleteAsync(string logId, string cardNumber)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(logId);
            ArgumentException.ThrowIfNullOrWhiteSpace(cardNumber);

            var container = await GetContainerAsync();

            try
            {
                var response = await container.ReadItemAsync<CreditCardLog>(
                    logId,
                    new PartitionKey(cardNumber));

                var log = response.Resource;
                log.IsDeleted = true;

                var replaceResponse = await container.ReplaceItemAsync(
                    log,
                    log.Id,
                    new PartitionKey(cardNumber));

                return replaceResponse.Resource;
            }
            catch (CosmosException exception)
                when (exception.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
        }
    }
}
