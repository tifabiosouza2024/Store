using FS.Store.Core.Helper;
using FS.Store.Core.Interfaces;
using FS.Store.Model.Dtos.SupplierPayment;
using FS.Store.Model.Entity;
using FS.Store.Model.Extensions;
using FS.Store.WebAPI.Areas.Admin.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FS.Store.WebAPI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "SUPER,ADMIN,MANAGER,SELLER")]
    public class SupplierPaymentController(ISupplierInvoiceService supplierInvoiceService
        , InvoiceHelper invoiceHelper
        , ISupplierService supplierService) : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> RegisterPayment(long supplierId)
        {
            decimal totalAmountDue = 0;
            if (supplierId.IsGreaterThanZero())
            {
                totalAmountDue = await supplierInvoiceService.GetTotalOpenInvoicesAmountAsync(supplierId);
            }
            IEnumerable<Supplier>? suppliers = await supplierService.GetAllAsync();
            var vm = new RegisterSuplierPaymentViewModel()
            {
                SupplierId = supplierId,
                TotalAmountDue = totalAmountDue,
                Date = DateTime.Now,
                Suppliers = suppliers?.Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.TradeName
                }) ?? []
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> RegisterPayment(long supplierId, RegisterSuplierPaymentViewModel vm)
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

            await invoiceHelper.PayAnInvoice(vm.ToDto<RegisterSuplierPaymentDto>());
            return RedirectToAction("Index", "SupplierInvoice");
        }
    }
}
