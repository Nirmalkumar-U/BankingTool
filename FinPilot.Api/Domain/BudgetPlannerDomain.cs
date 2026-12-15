using FinPilot.Library.Dto.RequestDto.BudgetPlanner;
using FinPilot.Library.Service;

namespace FinPilot.Api.Domain
{
    public interface IBudgetPlannerDomain
    {
        Task<HttpResponseMessage> CreateBudgetPlanner(CreateBudgetPlannerRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> UpdateBudgetPlanner(UpdateBudgetPlannerRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> DeleteBudgetPlanner(DeleteBudgetPlannerRequest requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetBudgetPlannerList(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetBudgetPlannerDetail(GetBudgetPlannerByIdRequest requestObject, CancellationToken cancellationToken = default);
    }

    public class BudgetPlannerDomain(IBudgetPlannerService budgetPlannerService) : IBudgetPlannerDomain
    {
        private readonly IBudgetPlannerService _budgetPlannerService = budgetPlannerService;

        public async Task<HttpResponseMessage> CreateBudgetPlanner(CreateBudgetPlannerRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            return await _budgetPlannerService.CreateBudgetPlanner(requestObject, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> UpdateBudgetPlanner(UpdateBudgetPlannerRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            return await _budgetPlannerService.UpdateBudgetPlanner(requestObject, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> DeleteBudgetPlanner(DeleteBudgetPlannerRequest requestObject, CancellationToken cancellationToken = default)
        {
            return await _budgetPlannerService.DeleteBudgetPlanner(requestObject, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetBudgetPlannerList(CancellationToken cancellationToken = default)
        {
            return await _budgetPlannerService.GetBudgetPlannerList(cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetBudgetPlannerDetail(GetBudgetPlannerByIdRequest requestObject, CancellationToken cancellationToken = default)
        {
            return await _budgetPlannerService.GetBudgetPlannerDetail(requestObject, cancellationToken).ConfigureAwait(false);
        }
    }
}
