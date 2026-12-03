namespace FinPilot.Library.Model
{
    public class City : BaseSchema
    {
        public int CityId { get; set; }
        public int StateId { get; set; } 
        public string CityName { get; set; }
        public string PostalCode { get; set; }

        // Optional Navigation Property
        public virtual State State { get; set; }
    }
}
