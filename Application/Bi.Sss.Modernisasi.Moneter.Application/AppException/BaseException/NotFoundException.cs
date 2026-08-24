using System.Net;

namespace Bi.Sss.Modernisasi.Moneter.Application.AppException.BaseException
{
    public class NotFoundException : GlobalException
    {
        public NotFoundException(string resource, object id) : base($"{resource} tidak ditemukan ")
        {

        }

        public override int StatusCode => (int)HttpStatusCode.NotFound;
    }
}
