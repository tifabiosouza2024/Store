using FS.Store.DAL.Context;
using FS.Store.DAL.Interfaces;
using FS.Store.Model.Entity;

namespace FS.Store.DAL.Repository
{
    public class SupplierRepository(AppDbContext _dbContext) : BaseRepository<Supplier, long>(_dbContext), ISupplierRepository
    {
    }
}
