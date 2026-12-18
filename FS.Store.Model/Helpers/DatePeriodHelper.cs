using FS.Store.Model.Enums;
using System.Diagnostics.CodeAnalysis;

namespace FS.Store.Model.Helpers
{
    public static class DatePeriodHelper
    {
        public static void Adjust([NotNull] ref DateTime? startDate, [NotNull] ref DateTime? endDate, [NotNull] ref DatePeriodEnum? period)
        {
            if (DatePeriodEnum.Custom == period && startDate != null && endDate != null)
            {
                return;
            }
            if (period == null && startDate != null && endDate != null)
            {
                period = DatePeriodEnum.Custom;
                return;
            }

            var today = DateTime.Today;

            period ??= DatePeriodEnum.CurrentMonth;

            var (start, end) = GetPeriod(period.Value, today);

            startDate ??= start;
            endDate ??= end;
        }

        private static (DateTime? Start, DateTime? End) GetPeriod(DatePeriodEnum period, DateTime today)
        {
            return period switch
            {
                DatePeriodEnum.CurrentMonth => (
                    FirstDayOfMonth(today),
                    today
                ),

                DatePeriodEnum.PreviousMonth => (
                    FirstDayOfMonth(today.AddMonths(-1)),
                    LastDayOfMonth(today.AddMonths(-1))
                ),

                DatePeriodEnum.Last30Days => (
                    today.AddDays(-30),
                    today
                ),

                DatePeriodEnum.Today => (
                    today,
                    today
                ),

                DatePeriodEnum.CurrentWeek => (
                    FirstDayOfWeek(today),
                    today
                ),

                DatePeriodEnum.PreviousWeek => (
                    FirstDayOfWeek(today).AddDays(-7),
                    FirstDayOfWeek(today).AddDays(-1)
                ),

                DatePeriodEnum.CurrentYear => (
                    new DateTime(today.Year, 1, 1),
                    today
                ),

                DatePeriodEnum.PreviousYear => (
                    new DateTime(today.Year - 1, 1, 1),
                    new DateTime(today.Year - 1, 12, 31)
                ),

                DatePeriodEnum.AllTime => (
                // Data fixa, pois antes deste período o sistema ainda não havia lançado.
                    new DateTime(2026, 01, 01),
                    today
                ),

                _ => throw new ArgumentOutOfRangeException(nameof(period), period, "Invalid date period.")
            };
        }

        private static DateTime FirstDayOfMonth(DateTime date)
            => new(date.Year, date.Month, 1);

        private static DateTime LastDayOfMonth(DateTime date)
            => FirstDayOfMonth(date).AddMonths(1).AddDays(-1);

        private static DateTime FirstDayOfWeek(DateTime date)
            => date.Date.AddDays(-((int)date.DayOfWeek + 6) % 7);
    }
}
