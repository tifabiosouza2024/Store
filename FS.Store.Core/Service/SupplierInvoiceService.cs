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
            , long? invoiceNumber
            , SupplierInvoiceStatusEnum? status
            , DateTime? startDate
            , DateTime? endDate
            , Func<IQueryable<SupplierInvoice>, IQueryable<SupplierInvoice>>? orderBy = null
            , Dictionary<string, string>? dynamicSorts = null)
            => await base.GetAllPagedAsync(currentPage: currentPage, qttPerPage: qttPerPage, filter: f
                => (supplierId == null || f.SupplierId == supplierId)
                && (invoiceNumber == null || f.InvoiceNumber == invoiceNumber)
                && (status == null || (status == SupplierInvoiceStatusEnum.Owe ? f.Status != SupplierInvoiceStatusEnum.Paid : f.Status == status))
                && (startDate == null || f.Date.Date >= startDate.Value.Date)
                && (endDate == null || f.Date.Date <= endDate.Value.Date)
                && (f.OperationId == currentUserHelper.CurrentOperationId)
            , orderBy: orderBy, dynamicSorts: dynamicSorts);

        public async Task<IEnumerable<SupplierInvoice>?> GetOldestOpenInvoiceAsync(long supplierId)
            => await base.GetAllAsync(filter: x
                => x.Status != SupplierInvoiceStatusEnum.Paid
                && x.OperationId == currentUserHelper.CurrentOperationId
                && x.SupplierId == supplierId
            , orderBy: q => q.OrderBy(d => d.Id));

        public async Task<decimal> GetTotalOpenInvoicesAmountAsync(long? supplierId)
        {
            var supplierInvoices = await GetAllAsync(filter: x
                => x.Status != SupplierInvoiceStatusEnum.Paid
                && x.OperationId == currentUserHelper.CurrentOperationId
                && (supplierId == null || x.SupplierId == supplierId));

            return supplierInvoices?.Sum(s => s.RemainingAmount) ?? 0;

        }
    }
}
