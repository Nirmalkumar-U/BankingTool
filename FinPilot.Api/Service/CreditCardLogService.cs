using FinPilot.Library.CosmosModel;
using Microsoft.Azure.Cosmos;

namespace FinPilot.Api.Service
{
    public class CreditCardLogService
    {
        private readonly Container _container;

        public CreditCardLogService(CosmosClient cosmosClient, IConfiguration configuration)
        {
            var databaseName = configuration["FinPilotCosmosDb:DatabaseName"]
                ?? throw new InvalidOperationException("FinPilotCosmosDb:DatabaseName is not configured.");
            var containerName = configuration["FinPilotCosmosDb:CreditCardLogContainerName"]
                ?? throw new InvalidOperationException("FinPilotCosmosDb:CreditCardLogContainerName is not configured.");

            _container = cosmosClient
                .GetDatabase(databaseName)
                .GetContainer(containerName);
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

            var response = await _container.CreateItemAsync(
                log,
                new PartitionKey(log.CardNumber));

            return response.Resource;
        }

        public async Task<List<CreditCardLog>> GetByCardAsync(string cardNumber)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(cardNumber);

            var query = new QueryDefinition(
                "SELECT * FROM c WHERE c.cardNumber = @cardNumber AND c.isDeleted = false")
                .WithParameter("@cardNumber", cardNumber.Trim());

            var iterator = _container.GetItemQueryIterator<CreditCardLog>(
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

            try
            {
                var response = await _container.ReadItemAsync<CreditCardLog>(
                    logId,
                    new PartitionKey(cardNumber));

                var log = response.Resource;
                log.IsDeleted = true;

                var replaceResponse = await _container.ReplaceItemAsync(
                    log,
                    log.id,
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
