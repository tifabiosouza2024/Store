using FS.Store.Core.Exceptions;
using FS.Store.Core.Helper;
using FS.Store.Core.Interfaces;
using FS.Store.DAL.Interfaces;
using FS.Store.Model.Elements;
using FS.Store.Model.Entity;
using System.Linq.Expressions;

namespace FS.Store.Core.Service
{
    public class SellerTotalSalesService(ISellerTotalSalesRepository repository
        , CurrentUserHelper currentUserHelper) : BaseService<SellerTotalSales, long>(repository), ISellerTotalSalesService
    {
        public Task CreateSellerTotalSalesAsync(SellerTotalSales sellerTotalSales)
        {
            DateTime currentDate = DateTime.Today;

            ServiceException.ThrowIf(sellerTotalSales.Date > currentDate, "A data de venda não pode ser superior a data atual.");

            ServiceException.ThrowIfNull(currentUserHelper.IsAuthenticated, "Usuário não autenticado.");

            sellerTotalSales.SellerId = currentUserHelper.UserId;
            sellerTotalSales.OperationId = currentUserHelper.CurrentOperationId;

            return repository.AddOrUpdateAsync(sellerTotalSales);
        }

        public async Task<Pagination<SellerTotalSales>> GetTotalSalesAsync(int page, int qttPerPage, DateTime startDate, DateTime endDate, Dictionary<string, string>? dynamicSorts = null, Guid? sellerId = null)
        {
            var seller = currentUserHelper.IsManagerOrGreater ? sellerId : currentUserHelper.UserId;

            Expression<Func<SellerTotalSales, bool>>? filter = c
                => (seller == null || c.SellerId == seller)
                && (currentUserHelper.IsManagerOrGreater && c.Date.Date >= startDate.Date && c.Date.Date <= endDate.Date || c.Date >= DateTime.Today.AddDays(-30))
                && currentUserHelper.CurrentOperationId == c.OperationId;

            Pagination<SellerTotalSales> pagination = await base.GetAllPagedAsync(page, qttPerPage, filter: filter, orderBy: q => q.OrderByDescending(c => c.Date).ThenBy(s => s.Seller!.Name), dynamicSorts: dynamicSorts);

            return pagination;
        }
        public async Task<decimal> GetSumTotalSalesAsync(DateTime startDate, DateTime endDate, Guid? sellerId = null)
        {
            var seller = currentUserHelper.IsManagerOrGreater ? sellerId : currentUserHelper.UserId;

            Expression<Func<SellerTotalSales, bool>>? filter = c
                => (seller == null || c.SellerId == seller)
                && (currentUserHelper.IsManagerOrGreater && c.Date.Date >= startDate.Date && c.Date.Date <= endDate.Date || c.Date >= DateTime.Today.AddDays(-30))
                && currentUserHelper.CurrentOperationId == c.OperationId;

            decimal sum = await base.SumAsync(c => c.Amount, filter: filter);

            return sum;
        }
    }
}
