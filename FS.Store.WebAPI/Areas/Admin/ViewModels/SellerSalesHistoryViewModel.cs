using FS.Store.Model.Elements;
using FS.Store.Model.Entity;
using FS.Store.Model.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FS.Store.WebAPI.Areas.Admin.ViewModels
{
    public class SellerSalesHistoryViewModel
    {

        public Pagination<SellerTotalSales>? Pagination { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public DatePeriodEnum? Period { get; set; }

        public Guid? UserId { get; set; }

        public IEnumerable<SelectListItem>? Users { get; set; } = [];
    }
}
