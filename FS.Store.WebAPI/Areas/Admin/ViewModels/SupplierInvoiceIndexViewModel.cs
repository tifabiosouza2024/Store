using FS.Store.Model.Elements;
using FS.Store.Model.Entity;
using FS.Store.Model.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FS.Store.WebAPI.Areas.Admin.ViewModels
{
    public class SupplierInvoiceIndexViewModel
    {
        public Pagination<SupplierInvoice>? Invoices { get; set; }
        public string? Search { get; set; }
        public SupplierInvoiceStatusEnum? Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DatePeriodEnum? Period { get; set; }
        public decimal TotalAmountDue { get; set; }

        public long? SupplierId { get; set; }
        public IEnumerable<SelectListItem> Suppliers { get; set; } = [];

    }
}
