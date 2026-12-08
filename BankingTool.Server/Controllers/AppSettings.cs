namespace FinPilot.Server.Controllers
{
    public class AppSettings
    {
        public String? BaseUrl { get; set; }
        public String? FinPilotBaseUrl { get; set; }
        public String? ApiKey { get; set; }
        public String? IsEncryptionEnabled { get; set; }
        public String? FieldsToEncrypt { get; set; }
    }
}