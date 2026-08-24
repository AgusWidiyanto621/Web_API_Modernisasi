namespace Bi.Sss.Modernisasi.Moneter.Application.AppException.BaseException
{
    public class ConfilctException : GlobalException
    {
        public ConfilctException(string message) : base(message)
        {
        }

        public override int StatusCode => 409;
    }
}
