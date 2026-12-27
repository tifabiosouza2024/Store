using FS.Store.DAL.Context;
using FS.Store.DAL.Interfaces;
using FS.Store.Model.Entity;

namespace FS.Store.DAL.Repository
{
    public class SupplierPaymentRepository(AppDbContext _dbContext) : BaseRepository<SupplierPayment, long>(_dbContext), ISupplierPaymentRepository
    {
    }
}
