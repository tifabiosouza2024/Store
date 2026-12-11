using FS.Store.Core.Helper;
using FS.Store.Core.Interfaces;
using FS.Store.DAL.Interfaces;
using FS.Store.Model.Entity;
using FS.Store.Model.Enums;

namespace FS.Store.Core.Service
{
    public class OperationUserRoleService(IOperationUserRoleRepository repository
        , CurrentUserHelper currentUserHelper) : BaseService<OperationUserRole, long>(repository), IOperationUserRoleService
    {
        public async Task<IEnumerable<OperationUserRole>?> FindAllOperationsByUserIdAsync(RoleStatusEnum? status = null)
        {
            var our = await repository.GetAllAsync(o => o.UserId == currentUserHelper.UserId && o.IsActive && (status == null || status == o.Status));
            return our;
        }

        public async Task<IEnumerable<OperationUserRole>?> GetAllUsersAsync()
        {
            var our = await repository.GetAllAsync(o => o.OperationId == currentUserHelper.CurrentOperationId && o.IsActive);
            return our;
        }
    }
}
