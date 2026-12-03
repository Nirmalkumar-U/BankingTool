using FinPilot.Library.Dto.BaseDto;

namespace FinFlow.Repository.IRepository
{
    public interface ICommonRepository
    {
        Task<List<DropDownDto>> GetAllStateDropDownList(); 
        Task SaveTransaction();
    }
}
