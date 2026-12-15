using FinPilot.Library.Dto.RequestDto.BudgetPlanner;

namespace FinPilot.Library.Service
{
    public interface IBudgetPlannerService
    {
        Task<HttpResponseMessage> CreateBudgetPlanner(CreateBudgetPlannerRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> UpdateBudgetPlanner(UpdateBudgetPlannerRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> DeleteBudgetPlanner(DeleteBudgetPlannerRequest requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetBudgetPlannerList(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetBudgetPlannerDetail(GetBudgetPlannerByIdRequest requestObject, CancellationToken cancellationToken = default);
    }

    public class BudgetPlannerService(IHttpClientFactory httpClientFactory, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        : BaseFinFlowApiService(httpClientFactory, httpContextAccessor), IBudgetPlannerService
    {
        public async Task<HttpResponseMessage> CreateBudgetPlanner(CreateBudgetPlannerRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.CreateBudgetPlannerPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> UpdateBudgetPlanner(UpdateBudgetPlannerRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.UpdateBudgetPlannerPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> DeleteBudgetPlanner(DeleteBudgetPlannerRequest requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.DeleteBudgetPlannerPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetBudgetPlannerList(CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetBudgetPlannerListPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetBudgetPlannerDetail(GetBudgetPlannerByIdRequest requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.GetBudgetPlannerDetailPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}
