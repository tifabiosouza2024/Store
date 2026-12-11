using FS.Store.Core.Extension;
using FS.Store.Core.Interfaces;
using FS.Store.Model.Elements;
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
    [Area("admin")]
    [Authorize(Roles = "ADMIN,MANAGER,SELLER")]
    public class SaleController(ISellerTotalSalesService sellerTotalSalesService
        , IOperationUserRoleService operationUserRoleService) : Controller
    {
        public async Task<IActionResult> Index(int page, int qttPerPage, DateTime? startDate, DateTime? endDate, DatePeriodEnum? period, Guid? UserId)
        {
            period = User.IsManagerOrGreater() ? period : DatePeriodEnum.Last30Days;
            var sorting = this.GetSorting();
            DatePeriodHelper.Adjust(ref startDate, ref endDate, ref period);

            Pagination<SellerTotalSales> sellerTotalSale = await sellerTotalSalesService.GetTotalSalesAsync(page: page, qttPerPage: qttPerPage, startDate.Value, endDate.Value, sorting, UserId);
            SellerSalesHistoryViewModel vm = new()
            {
                Pagination = sellerTotalSale,
                TotalAmount = await sellerTotalSalesService.GetSumTotalSalesAsync(startDate.Value, endDate.Value, UserId),
                EndDate = endDate,
                Period = period,
                StartDate = startDate,
                UserId = UserId,
                Users = User.IsManagerOrGreater() ? (await operationUserRoleService.GetAllUsersAsync()).Select(u => new SelectListItem
                {
                    Value = u.UserId.ToString(),
                    Text = u.User.Name
                }) : null
            };
            return View(vm);
        }

        public IActionResult CreateSellerTotalSale()
        {
            return View(new SellerTotalSalesViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSellerTotalSale(SellerTotalSalesViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            await sellerTotalSalesService.CreateSellerTotalSalesAsync(vm.ToDto<SellerTotalSales>());
            return RedirectToAction("Index");
        }
    }
}
