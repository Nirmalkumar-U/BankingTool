using Microsoft.AspNetCore.Http;
using System.Text;
using System.Text.Json;


namespace FinPilot.Library.Service
{
    public class BaseFinFlowApiService(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
    {
        public const string HttpClientName = "FinFlowApi";

        private readonly IHttpClientFactory _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));

        private readonly JsonSerializerOptions _jsonSerializerOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        public async Task<HttpRequestMessage> GetRequestHeader(HttpRequestMessage request)
        {
            ArgumentNullException.ThrowIfNull(request);
            if (_httpContextAccessor.HttpContext?.Request.Headers.TryGetValue("Authorization", out var authorizationValues) == true)
            {
                var authorization = authorizationValues.FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(authorization) && !request.Headers.Contains("Authorization"))
                    request.Headers.TryAddWithoutValidation("Authorization", authorization);
            }
            return await Task.FromResult(request);
        }

        public HttpRequestMessage CreatePostRequest<T>(T content, string uri)
        {
            ArgumentNullException.ThrowIfNull(content);

            if (string.IsNullOrWhiteSpace(uri))
                throw new ArgumentException("A FinFlow API URI is required.", nameof(uri));

            return new HttpRequestMessage(HttpMethod.Post, uri)
            {
                Content = new StringContent(JsonSerializer.Serialize(content, _jsonSerializerOptions), Encoding.UTF8, "application/json")
            };
        }

        public HttpRequestMessage CreateGetRequest(string uri, IReadOnlyDictionary<string, string> queryParams = null)
        {
            if (queryParams is null or { Count: 0 })
                return new HttpRequestMessage(HttpMethod.Get, uri);

            var encodedParams = queryParams.Where(x => x.Value is not null)
                .Select(x => $"{Uri.EscapeDataString(x.Key)}={Uri.EscapeDataString(x.Value!)}");

            var separator = uri.Contains('?') ? "&" : "?";
            return new HttpRequestMessage(HttpMethod.Get, $"{uri}{separator}{string.Join("&", encodedParams)}");
        }

        public async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken = default)
        {
            var requestMessage = await GetRequestHeader(request);

            var client = _httpClientFactory.CreateClient(HttpClientName);

            return await client.SendAsync(requestMessage, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
        }
    }
}
