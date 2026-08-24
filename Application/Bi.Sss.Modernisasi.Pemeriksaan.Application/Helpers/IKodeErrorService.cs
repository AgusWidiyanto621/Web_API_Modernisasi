using Bi.Sss.Modernisasi.Library.Model.Dtos.Administration.Response.KodeError;
using Bi.Sss.Modernisasi.Library.Model.Messages.Response;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Application.Helpers
{
    public interface IKodeErrorService
    {
        Task<ResponseServiceModel<KodeErrorDto?>> GetKodeErrorAsync(string code);
    }
}
