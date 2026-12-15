using FinPilot.Library;
using FinPilot.Library.Dto.BaseDto;

namespace FinFlow.Repository.IRepository
{
    public interface IRoleRepository
    {
        Task<List<DropDownDto>> GetRoleListDropDown();
        Task<Role> GetRoleByRoleId(int roleId);
    }
}
