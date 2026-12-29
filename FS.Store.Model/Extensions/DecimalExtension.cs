namespace FS.Store.Model.Extensions
{
    public static class DecimalExtension
    {
        public static bool IsGreaterThanZero(this decimal val)
            => val > 0;
        public static bool IsGreaterThanZero(this decimal? val)
            => val.HasValue && val.Value > 0;
    }
}
