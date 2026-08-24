using Bi.Sss.Modernisasi.Library.Model.Messages.Response;
using Microsoft.AspNetCore.Mvc;

namespace Bi.Sss.Modernisasi.Moneter.Application.Helpers
{
    public class ResponseFactoryExecutor : IResponseFactoryExecutor
    {
        private readonly IKodeErrorService _kodeErrorService;

        public ResponseFactoryExecutor(IKodeErrorService kodeErrorService)
        {
            _kodeErrorService = kodeErrorService;
        }

        public async Task<IActionResult> SuccessAsync<T>(T data, string code = "SUCCESS")
        {
            var meta = await _kodeErrorService.GetKodeErrorAsync(code);

            var response = ResponseFactory.Success(
                data,
                meta?.Data?.Deskripsi ?? "Success",
                code
            );

            return new ObjectResult(response)
            {
                StatusCode = meta?.Data?.HttpStatus ?? 200
            };
        }

        public async Task<IActionResult> CreatedAsync<T>(T data, string code = "0000")
        {
            var meta = await _kodeErrorService.GetKodeErrorAsync(code);

            var response = ResponseFactory.Created(
                data,
                meta?.Data?.Deskripsi ?? "Created",
                code
            );

            return new ObjectResult(response)
            {
                StatusCode = meta?.Data?.HttpStatus ?? 201
            };
        }

        public async Task<IActionResult> FailAsync<T>(string code)
        {
            var meta = await _kodeErrorService.GetKodeErrorAsync(code);

            var response = ResponseFactory.Fail<T>(
                meta?.Data?.Deskripsi ?? "Bad request",
                code
            );

            return new ObjectResult(response)
            {
                StatusCode = meta?.Data?.HttpStatus ?? 400
            };
        }
        public async Task<IActionResult> FailAsync<T>(string code, string message)
        {
            var meta = await _kodeErrorService.GetKodeErrorAsync(code);

            var response = ResponseFactory.Fail<T>(
                string.IsNullOrWhiteSpace(message) ? meta?.Data!.Deskripsi ?? "Bad request" : message,
                code
            );

            return new ObjectResult(response)
            {
                StatusCode = meta?.Data!.HttpStatus ?? 400
            };
        }
        public async Task<IActionResult> NotFoundAsync<T>(string code)
        {
            var meta = await _kodeErrorService.GetKodeErrorAsync(code);

            var response = ResponseFactory.NotFound<T>(
                meta?.Data?.Deskripsi ?? "Data not found",
                code
            );

            return new ObjectResult(response)
            {
                StatusCode = meta?.Data?.HttpStatus ?? 404
            };
        }

        public async Task<IActionResult> ErrorAsync<T>(string code)
        {
            var meta = await _kodeErrorService.GetKodeErrorAsync(code);

            var response = ResponseFactory.ServerError<T>(
                meta?.Data?.Deskripsi ?? "Internal server error",
                code
            );

            return new ObjectResult(response)
            {
                StatusCode = meta?.Data?.HttpStatus ?? 500
            };
        }
    }
}
