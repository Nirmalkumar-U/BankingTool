using Newtonsoft.Json;

namespace FinPilot.Library.CosmosModel
{
    public class CreditCardLog
    {
        public string id { get; set; } = Guid.NewGuid().ToString();

        [JsonProperty("amount")]
        public decimal Amount { get; set; }

        [JsonProperty("paymentType")]
        public string PaymentType { get; set; } = string.Empty;

        [JsonProperty("cardNumber")]
        public string CardNumber { get; set; } = string.Empty;

        [JsonProperty("merchantName")]
        public string MerchantName { get; set; } = string.Empty;

        [JsonProperty("description")]
        public string Description { get; set; } = string.Empty;

        [JsonProperty("paymentDate")]
        public DateTime PaymentDate { get; set; }

        [JsonProperty("isDeleted")]
        public bool IsDeleted { get; set; }
    }
}
