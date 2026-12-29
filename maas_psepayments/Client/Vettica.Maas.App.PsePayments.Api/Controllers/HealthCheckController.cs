using Microsoft.AspNetCore.Mvc;

namespace Vettica.Maas.App.PsePayments.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthCheckController : ControllerBase
    {
        public HealthCheckController()
        {

        }

        [HttpGet]
        public async Task<ActionResult> Check()
        {
            return await Task<OkResult>.Run(() =>
            {
                return Ok();
            });
        }
    }
}
