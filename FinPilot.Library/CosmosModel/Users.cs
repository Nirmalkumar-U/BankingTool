namespace FinPilot.Library.CosmosModel
{
    public class Users : BaseSchema
    {
        public string id { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string Password { get; set; } = string.Empty;
        public string EmailId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int CityId { get; set; }
        public int StateId { get; set; }
        public bool IsActive { get; set; }
    }
}
