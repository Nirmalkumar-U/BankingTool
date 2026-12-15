using FinPilot.Library.Dto.RequestDto.User;

namespace FinPilot.Library.Service
{
    public interface IUserService
    {
        Task<HttpResponseMessage> Login(LoginRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> CreateToken(CreateTokenRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetUserInitialLoad(GetUserInitialLoadRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetCityDropDownListByStateId(GetCityListRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> SaveUser(SaveUserRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetUserList(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> Test(int userId, CancellationToken cancellationToken = default);
    }

    public class UserService(IHttpClientFactory httpClientFactory, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        : BaseFinFlowApiService(httpClientFactory, httpContextAccessor), IUserService
    {
        public async Task<HttpResponseMessage> Login(LoginRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.LoginPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> CreateToken(CreateTokenRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.CreateTokenPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetUserInitialLoad(GetUserInitialLoadRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.GetUserInitialLoadPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetCityDropDownListByStateId(GetCityListRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.GetCityDropDownListByStateIdPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> SaveUser(SaveUserRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.SaveUserPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetUserList(CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetUserListPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> Test(int userId, CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.TestUserPath, new Dictionary<string, string> { ["userId"] = userId.ToString() });
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}
