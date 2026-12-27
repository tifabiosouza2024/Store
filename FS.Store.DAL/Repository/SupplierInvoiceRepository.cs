using FS.Store.DAL.Context;
using FS.Store.DAL.Interfaces;
using FS.Store.Model.Entity;

namespace FS.Store.DAL.Repository
{
    public class SupplierInvoiceRepository(AppDbContext _dbContext) : BaseRepository<SupplierInvoice, long>(_dbContext), ISupplierInvoiceRepository
    {
    }
}
