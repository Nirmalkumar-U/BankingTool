using FinPilot.Library.Dto.RequestDto.BudgetPlanner;
using FinPilot.Library.Dto.ResponseDto;

namespace FinFlow.Service.IService
{
    public interface IBudgetPlannerService
    {
        Task<bool> CreateBudgetPlanner(CreateBudgetPlannerRequest request);
        Task<bool> UpdateBudgetPlanner(UpdateBudgetPlannerRequest request);
        Task<bool> DeleteBudgetPlanner(int budgetPlannerId);
        Task<GetBudgetPlannerListResponse> GetBudgetPlannerList();
        Task<GetBudgetPlannerDetailResponse> GetBudgetPlannerDetail(int budgetPlannerId);
    }
}
