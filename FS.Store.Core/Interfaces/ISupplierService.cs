using FS.Store.Model.Entity;

namespace FS.Store.Core.Interfaces
{
    public interface ISupplierService : IBaseService<Supplier, long>
    {
        Task<Supplier> AddOrUpdateAsync(Supplier supplier);

        Task<IEnumerable<Supplier>?> GetAllAsync(string? search = null
            , Func<IQueryable<Supplier>, IQueryable<Supplier>>? orderBy = null
            , Dictionary<string, string>? dynamicSorts = null);

        Task CreateSupplierContact(SupplierContact contact);
        Task<IEnumerable<SupplierContact>?> GetSupplierContactsAsync(long supplierId);
    }
}
