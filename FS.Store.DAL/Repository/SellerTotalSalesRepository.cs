using FS.Store.DAL.Context;
using FS.Store.DAL.Interfaces;
using FS.Store.Model.Entity;

namespace FS.Store.DAL.Repository
{
    public class SellerTotalSalesRepository(AppDbContext _dbContext) : BaseRepository<SellerTotalSales, long>(_dbContext), ISellerTotalSalesRepository
    {
    }
}
