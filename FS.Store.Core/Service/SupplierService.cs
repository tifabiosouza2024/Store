using FS.Store.Core.Exceptions;
using FS.Store.Core.Helper;
using FS.Store.Core.Interfaces;
using FS.Store.DAL.Interfaces;
using FS.Store.Model.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FS.Store.Core.Service
{
    public class SupplierService(ISupplierRepository repository
        , CurrentUserHelper currentUserHelper
        , ILogger<SupplierService> logger) : BaseService<Supplier, long>(repository), ISupplierService
    {
        public async Task<Supplier> AddOrUpdateAsync(Supplier supplier)
        {
            ServiceException.ThrowIf(currentUserHelper.CurrentOperationId == Guid.Empty, "É necessário selecionar uma operação para continuar.");

            var operationId = currentUserHelper.CurrentOperationId;

            if (supplier.Id > 0)
            {
                ServiceException.ThrowIf(!await repository.ExistsAsync(c => c.Id == supplier.Id && c.OperationId == operationId), "Fornecedor não encontrado.");
                supplier.ChangedByUserId = currentUserHelper.UserId;
            }
            else
            {
                supplier.CreatedByUserId = currentUserHelper.UserId;
            }
            supplier.OperationId = operationId;
            return await repository.AddOrUpdateAsync(supplier);
        }

        public async Task CreateSupplierContact(SupplierContact contact)
        {
            var supplier = await FindByIdAsync(contact.SupplierId);

            ServiceException.ThrowIfNull(supplier, "Fornecedor não encontrado");
            supplier.SupplierContacts ??= [];
            supplier.SupplierContacts?.Add(contact);

            await SaveChangesAsync();

            logger.LogInformation("Contato do fornecedor criado com sucesso");
        }

        public async Task<IEnumerable<SupplierContact>?> GetSupplierContactsAsync(long supplierId)
        {
            var supplier = await FindByIdAsync(supplierId);
            return supplier?.SupplierContacts;
        }

        public async Task<IEnumerable<Supplier>?> GetAllAsync(string? search = null
            , Func<IQueryable<Supplier>, IQueryable<Supplier>>? orderBy = null
            , Dictionary<string, string>? dynamicSorts = null)
        {
            var operationId = currentUserHelper.CurrentOperationId;

            var users = await base.GetAllAsync(filter: s
                => s.OperationId == operationId
                && (string.IsNullOrEmpty(search) || s.TradeName.Contains(search))
                , orderBy: orderBy
                , dynamicSorts: dynamicSorts);

            return users;
        }

        public async Task<Supplier?> FindByIdAsync(long id)
        {
            return await base.FirstOrDefaultAsync(s => s.Id == id && s.OperationId == currentUserHelper.CurrentOperationId
                , includeProperties: q => q.Include(s => s.SupplierContacts));
        }
    }
}
