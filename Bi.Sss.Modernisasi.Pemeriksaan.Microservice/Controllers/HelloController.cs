using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace Bi.Sss.Modernisasi.Pemeriksaan.Microservice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HelloController : ControllerBase
    {
        static string? GetActualAsyncMethodName([CallerMemberName] string? name = null) => name;

        private readonly ILogger<HelloController> _logger;

        public HelloController(ILogger<HelloController> logger)
        {
            _logger = logger;
        }

        #region greetings(RequestModel requestModel)
        [HttpPost("greetings")]
        public async Task<IActionResult> Greetings()
        {
            BasicModel model = new BasicModel();

            model.Result = "Hello, now is " + DateTime.Now.ToString();
            model.Code = "00";
            model.Success = true;
            model.Message = "Get data successfully";

            return new JsonResult(model);
        }
        #endregion

        #region ping()
        [HttpPost("ping")]
        public async Task<IActionResult> Ping()
        {
            BasicModel model = new BasicModel();

            model.Result = DateTime.Now.ToString();
            model.Code = "00";
            model.Success = true;
            model.Message = "PONG!";

            return new JsonResult(model);
        }
        #endregion
    }

    public class BasicModel
    {
        public string Result { get; set; }
        public string Code { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
    }
}
