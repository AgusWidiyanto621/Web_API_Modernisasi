namespace Bi.Sss.Modernisasi.Moneter.Application.AppException
{
    public abstract class GlobalException : Exception
    {
        public abstract int StatusCode { get; }

        protected GlobalException (string message) : base(message) { }
        protected GlobalException (string message, Exception inner) : base(message, inner) { }
    }
}
