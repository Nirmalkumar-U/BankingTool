using FinPilot.Library.Dto.BaseDto;
using System.Text.Json;
using System.Text.Json.Serialization;


namespace FinPilot.Library.Helper
{
    public static class JsonHelper
    {
        public static JsonSerializerOptions Options 
        {
            get 
            {
                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    WriteIndented = true,
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.Never
                };

                options.Converters.Add(new JsonStringEnumConverter());
                return options;
            }
        }

        public static string SerializeObject<T>(T obj)
        {
            return JsonSerializer.Serialize(obj, Options);
        }

        public static T DeserializeObject<T>(string json)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(json);

            return JsonSerializer.Deserialize<T>(json, Options)
                ?? throw new JsonException("The JSON response could not be deserialized.");
        }

        public static ErrorResponse DeserializeErrorResponse<T>(string json)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(json);

            var deserializationOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            deserializationOptions.Converters.Add(new JsonStringEnumConverter());

            var response = JsonSerializer.Deserialize<ResponseDto<T>>(json, deserializationOptions);

            return new ErrorResponse
            {
                Errors = response?.Errors ?? [],
                ValidationErrors = response?.ValidationErrors ?? []
            };
        }
    }
}
