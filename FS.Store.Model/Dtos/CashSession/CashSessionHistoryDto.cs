using FS.Store.Model.Elements;
using FS.Store.Model.Entity;
using FS.Store.Model.Enums;

namespace FS.Store.Model.Dtos.CashSession
{
    public class CashSessionHistoryDto
    {
        public Pagination<CashRegisterSession>? Pagination { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DatePeriodEnum? Period { get; set; }

        public decimal TotalAmount { get; set; }
    }
}
