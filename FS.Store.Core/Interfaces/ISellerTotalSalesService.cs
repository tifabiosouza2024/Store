using FS.Store.Model.Elements;
using FS.Store.Model.Entity;

namespace FS.Store.Core.Interfaces
{
    public interface ISellerTotalSalesService : IBaseService<SellerTotalSales, long>
    {
        Task CreateSellerTotalSalesAsync(SellerTotalSales sellerTotalSales);
        Task<Pagination<SellerTotalSales>> GetTotalSalesAsync(int page, int qttPerPage, DateTime startDate, DateTime endDate, Dictionary<string, string>? dynamicSorts = null, Guid? sellerId = null);
        Task<decimal> GetSumTotalSalesAsync(DateTime startDate, DateTime endDate, Guid? sellerId = null);
    }
}
