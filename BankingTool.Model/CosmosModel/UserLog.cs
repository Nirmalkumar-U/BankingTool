using Newtonsoft.Json;

namespace FinPilot.Library.CosmosModel
{
    public class UserLog
    {
        [JsonProperty("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [JsonProperty("userId")]
        public int UserId { get; set; }

        [JsonProperty("userName")]
        public string UserName { get; set; } = string.Empty;

        [JsonProperty("loginDateTime")]
        public DateTime LoginDateTime { get; set; }

        [JsonProperty("logOutDateTime")]
        public DateTime? LogOutDateTime { get; set; }

        [JsonProperty("isLoggedOut")]
        public bool IsLoggedOut { get; set; }
    }
}
