using Microsoft.AspNetCore.Mvc;

namespace Vettica.Maas.App.MTParking.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthCheckController : ControllerBase
    {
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
