namespace FS.Store.Model.Extensions
{
    public static class DateTimeExtension
    {
        public static DateTime SetCurrentTimeInDate(this DateTime date)
            => date.Date.Add(DateTime.Now.TimeOfDay);
    }
}
