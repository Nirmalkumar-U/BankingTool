using FinFlow.Repository.DataContext;
using FinFlow.Repository.IRepository;
using FinPilot.Library;
using FinPilot.Library.Dto.BaseDto;
using Microsoft.EntityFrameworkCore;

namespace FinFlow.Repository
{
    public class RoleRepository(DataContext.DataContext dataContext) : EntityRepository<Role>(dataContext), IRoleRepository
    {
        public async Task<List<DropDownDto>> GetRoleListDropDown()
        {
            return await dataContext.Role.Where(x => !x.IsDeleted).Select(z => new DropDownDto
            {
                Key = z.RoleId,
                Value = z.RoleCode + " | " + z.RoleName,
            }).ToListAsync();
        }
        public async Task<Role> GetRoleByRoleId(int roleId)
        {
            return await dataContext.Role.FirstOrDefaultAsync(x => !x.IsDeleted && x.RoleId == roleId);
        }
    }
}
