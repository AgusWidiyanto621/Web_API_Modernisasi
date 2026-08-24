using Microsoft.AspNetCore.Mvc;

namespace Bi.Sss.Modernisasi.Moneter.Application.Helpers
{
    public interface IResponseFactoryExecutor
    {
        Task<IActionResult> SuccessAsync<T>(T data, string code = "SUCCESS");
        Task<IActionResult> CreatedAsync<T>(T data, string code = "0000");
        Task<IActionResult> FailAsync<T>(string code);
        Task<IActionResult> FailAsync<T>(string code, string message);
        Task<IActionResult> NotFoundAsync<T>(string code);
        Task<IActionResult> ErrorAsync<T>(string code);
    }
}
