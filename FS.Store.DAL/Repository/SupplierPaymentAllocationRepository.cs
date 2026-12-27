using FS.Store.DAL.Context;
using FS.Store.DAL.Interfaces;
using FS.Store.Model.Entity;

namespace FS.Store.DAL.Repository
{
    public class SupplierPaymentAllocationRepository(AppDbContext _dbContext) : BaseRepository<SupplierPaymentAllocation, long>(_dbContext), ISupplierPaymentAllocationRepository
    {
    }
}
