using FS.Store.Core.Helper;
using FS.Store.Core.Interfaces;
using FS.Store.DAL.Interfaces;
using FS.Store.Model.Elements;
using FS.Store.Model.Entity;
using FS.Store.Model.Enums;

namespace FS.Store.Core.Service
{
    public class SupplierInvoiceService(ISupplierInvoiceRepository repository
        , CurrentUserHelper currentUserHelper) : BaseService<SupplierInvoice, long>(repository), ISupplierInvoiceService
    {
        public Task CreateNewInvoiceAsync(SupplierInvoice supplierInvoice)
        {
            supplierInvoice.CreatedByUserId = currentUserHelper.UserId;
            supplierInvoice.OperationId = currentUserHelper.CurrentOperationId;
            supplierInvoice.Status = SupplierInvoiceStatusEnum.Open;

            return repository.AddOrUpdateAsync(supplierInvoice);
        }

        public async Task<Pagination<SupplierInvoice>> GetAllPagedAsync(int? currentPage
            , int? qttPerPage
            , long? supplierId
            , string? invoiceNumber
            , SupplierInvoiceStatusEnum? status
            , DateTime? startDate
            , DateTime? endDate
            , Func<IQueryable<SupplierInvoice>, IQueryable<SupplierInvoice>>? orderBy = null
            , Dictionary<string, string>? dynamicSorts = null)
            => await base.GetAllPagedAsync(currentPage: currentPage, qttPerPage: qttPerPage, filter: f
                => (supplierId == null || f.SupplierId == supplierId)
                && (invoiceNumber == null || f.InvoiceNumber == invoiceNumber)
                && (status == null || f.Status == status)
                && (startDate == null || f.Date.Date >= startDate.Value.Date)
                && (endDate == null || f.Date.Date <= endDate.Value.Date)
                && (f.OperationId == currentUserHelper.CurrentOperationId)
            , orderBy: orderBy, dynamicSorts: dynamicSorts);

        public async Task<SupplierInvoice?> GetOldestOpenInvoiceAsync(long supplierId)
            => await base.FirstOrDefaultAsync(filter: x
                => x.Status != SupplierInvoiceStatusEnum.Paid
                && x.OperationId == currentUserHelper.CurrentOperationId
                && x.SupplierId == supplierId);

        public async Task<decimal> GetTotalOpenInvoicesAmountAsync(long supplierId)
            => await base.SumAsync(selector: x => x.Amount,
                filter: x
                => x.Status != SupplierInvoiceStatusEnum.Paid
                && x.OperationId == currentUserHelper.CurrentOperationId
                && x.SupplierId == supplierId);
    }
}
