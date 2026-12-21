using FS.Store.Core.Interfaces;
using FS.Store.Model.Entity;
using FS.Store.Model.Enums;
using FS.Store.Model.Extensions;
using FS.Store.WebAPI.Areas.Admin.ViewModels;
using FS.Store.WebAPI.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FS.Store.WebAPI.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "SUPER,ADMIN,MANAGER")]
    public class SupplierController(ISupplierService supplierService) : Controller
    {
        public async Task<IActionResult> Index(string? search)
        {

            var sorting = this.GetSorting();
            var suppliers = await supplierService.GetAllAsync(search, orderBy: q => q.OrderBy(c => c.TradeName), dynamicSorts: sorting);

            var model = new SupplierListViewModel()
            {
                Suppliers = suppliers
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new CreateSupplierViewModel
            {
                PersonType = PersonTypeEnum.LegalEntity
            };

            return View("Form", model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(long id)
        {
            var supplier = await supplierService.FindByIdAsync(id);

            if (supplier == null)
                return NotFound();

            var model = new CreateSupplierViewModel
            {
                Id = supplier.Id,
                PersonType = supplier.PersonType,
                LegalName = supplier.LegalName,
                TradeName = supplier.TradeName,
                TaxId = supplier.TaxId,
                Phone = supplier.Phone,
                Email = supplier.Email
            };

            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Form(CreateSupplierViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var supplier = new Supplier
            {
                PersonType = model.PersonType,
                LegalName = model.LegalName,
                TradeName = model.TradeName,
                TaxId = model.TaxId,
                Phone = model.Phone,
                Email = model.Email
            };

            supplier.Id = model.Id;
            await supplierService.AddOrUpdateAsync(supplier);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> SupplierContactList(long supplierId)
        {
            var contacts = await supplierService.GetSupplierContactsAsync(supplierId);
            var vm = new SupplierContactListViewModel
            {
                SupplierId = supplierId,
                SupplierName = contacts?.FirstOrDefault()?.Supplier?.TradeName ?? string.Empty,
                Contacts = contacts ?? []
            };

            return View(vm);
        }

        public async Task<IActionResult> CreateSupplierContact(long supplierId)
        {
            var supplier = await supplierService.GetAllAsync(orderBy: q => q.OrderBy(s => s.TradeName));
            SupplierContactCreateViewModel vm = new()
            {
                SupplierId = supplierId,
                Suppliers = supplier.Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.TradeName
                })
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSupplierContact(SupplierContactCreateViewModel vm)
        {

            if (!ModelState.IsValid)
            {
                var supplier = await supplierService.GetAllAsync(orderBy: q => q.OrderBy(s => s.TradeName));
                vm.Suppliers = supplier.Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.TradeName
                });
                return View(vm);
            }

            await supplierService.CreateSupplierContact(vm.ToDto<SupplierContact>());

            return RedirectToAction("SupplierContactList", new { supplierId = vm.SupplierId });
        }
    }
}
