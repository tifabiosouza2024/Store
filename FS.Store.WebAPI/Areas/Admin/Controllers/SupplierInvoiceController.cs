using FS.Store.Core.Interfaces;
using FS.Store.Model.Entity;
using FS.Store.Model.Enums;
using FS.Store.Model.Extensions;
using FS.Store.Model.Helpers;
using FS.Store.WebAPI.Areas.Admin.ViewModels;
using FS.Store.WebAPI.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FS.Store.WebAPI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "SUPER,ADMIN,MANAGER,SELLER")]
    public class SupplierInvoiceController(ISupplierService supplierService
        , ISupplierInvoiceService supplierInvoiceService) : Controller
    {

        public async Task<IActionResult> Index(int? page, int? qttPerPage, long? supplierId, DateTime? startDate, DateTime? endDate, DatePeriodEnum? period, string? search, SupplierInvoiceStatusEnum? status)
        {
            var sorts = this.GetSorting();
            DatePeriodHelper.Adjust(ref startDate, ref endDate, ref period);
            long? invoiceNumber = long.TryParse(search, out long parsed) ? parsed : null;
            var supplierInvoices = await supplierInvoiceService.GetAllPagedAsync(currentPage: page
                , qttPerPage: qttPerPage
                , supplierId: supplierId
                , invoiceNumber: invoiceNumber
                , status: status
                , startDate: startDate
                , endDate: endDate
                , orderBy: q => q.OrderByDescending(o => o.CreatedAt)
                , dynamicSorts: sorts);

            IEnumerable<Supplier>? suppliers = await supplierService.GetAllAsync();

            decimal totalAmountDue = await supplierInvoiceService.GetTotalOpenInvoicesAmountAsync(supplierId);

            var vm = new SupplierInvoiceIndexViewModel()
            {
                Invoices = supplierInvoices,
                StartDate = startDate,
                EndDate = endDate,
                Period = period,
                Search = search,
                Status = status,
                TotalAmountDue = totalAmountDue,
                SupplierId = supplierId,
                Suppliers = suppliers?.Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.TradeName
                }) ?? []
            };
            return View(vm);
        }

        public async Task<IActionResult> Create(long supplierId)
        {
            IEnumerable<Supplier>? suppliers = await supplierService.GetAllAsync();
            var vm = new SupplierInvoiceCreateViewModel()
            {
                Date = DateTime.Now,
                SupplierId = supplierId,
                Suppliers = suppliers?.Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.TradeName
                }) ?? []
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(SupplierInvoiceCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                IEnumerable<Supplier>? suppliers = await supplierService.GetAllAsync();
                vm.Suppliers = suppliers?.Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.TradeName
                }) ?? [];

                return View(vm);
            }

            await supplierInvoiceService.CreateNewInvoiceAsync(vm.ToDto<SupplierInvoice>());

            return RedirectToAction("Index");
        }
    }
}
