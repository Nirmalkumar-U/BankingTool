namespace FinPilot.Library.CosmosModel
{
    public class State : BaseSchema
    {
        public string id { get; set; } = string.Empty;
        public int StateId { get; set; }
        public string StateName { get; set; } = string.Empty;
        public string Abbreviation { get; set; }
    }
}
