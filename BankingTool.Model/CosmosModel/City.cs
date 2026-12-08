namespace FinPilot.Library.CosmosModel
{
    public class City : BaseSchema
    {
        public string id { get; set; } = string.Empty;
        public int CityId { get; set; }
        public int StateId { get; set; }
        public string CityName { get; set; } = string.Empty;
        public string PostalCode { get; set; }
    }
}
