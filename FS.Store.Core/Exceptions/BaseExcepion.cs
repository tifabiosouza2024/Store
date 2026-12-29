using System.Diagnostics.CodeAnalysis;

namespace FS.Store.Core.Exceptions
{

    public abstract class BaseException : Exception
    {
        protected BaseException() : base()
        {
        }
        protected BaseException(string message) : base(message)
        {
        }

        protected BaseException(string message, Exception innerException) : base(message, innerException)
        {
        }

        public static void ThrowIfNull([NotNull] object? value, string message)
        {
            if (value is null)
                throw new InvalidOperationException(message);
        }

        public static void ThrowIf([NotNullWhen(true)] bool condition, string message)
        {
            if (condition)
                throw new InvalidOperationException(message);
        }
    }
}
