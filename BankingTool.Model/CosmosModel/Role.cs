namespace FinPilot.Library.CosmosModel
{
    public class Role : BaseSchema
    {
        public string id { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string RoleCode { get; set; } = string.Empty;
        public int RoleLevel { get; set; }
    }
}
