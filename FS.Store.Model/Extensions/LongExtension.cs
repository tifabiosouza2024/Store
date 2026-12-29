namespace FS.Store.Model.Extensions
{
    public static class LongExtension
    {
        public static bool IsGreaterThanZero(this long val)
            => val > 0;
        public static bool IsGreaterThanZero(this long? val)
            => val.HasValue && val.Value > 0;
    }
}
