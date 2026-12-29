using Microsoft.AspNetCore.Mvc;

namespace Vettica.Maas.App.BankCo.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]

    public class HealthCheckController : ControllerBase
    {
        private readonly ILogger<HealthCheckController> _logger;

        public HealthCheckController(ILogger<HealthCheckController> logger)
        {
            this._logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult> Check()
        {
            return await Task<OkResult>.Run(() =>
            {
                return Ok();
            });
        }

        //[HttpGet]
        //public ActionResult Testing()
        //{
        //    try
        //    {
        //        throw new NotImplementedException();

        //    }
        //    catch (Exception ex)
        //    {
        //        this._logger.LogError("\n StackTrace: " + ex.StackTrace);
        //    }
        //    return null;
        //}
    }
}
