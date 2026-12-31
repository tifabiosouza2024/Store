using FS.Store.Model.Elements;
using FS.Store.Model.Entity;
using FS.Store.Model.Enums;

namespace FS.Store.Core.Interfaces
{
    public interface ISupplierInvoiceService : IBaseService<SupplierInvoice, long>
    {
        Task CreateNewInvoiceAsync(SupplierInvoice supplierInvoice);

        Task<IEnumerable<SupplierInvoice>?> GetOldestOpenInvoiceAsync(long supplierId);

        Task<decimal> GetTotalOpenInvoicesAmountAsync(long? supplierId);

        Task<Pagination<SupplierInvoice>> GetAllPagedAsync(int? currentPage
            , int? qttPerPage
            , long? supplierId
            , long? invoiceNumber
            , SupplierInvoiceStatusEnum? status
            , DateTime? startDate
            , DateTime? endDate
            , Func<IQueryable<SupplierInvoice>, IQueryable<SupplierInvoice>>? orderBy = null
            , Dictionary<string, string>? dynamicSorts = null);
    }
}
