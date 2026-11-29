using Microsoft.AspNetCore.Mvc;

namespace IPReport.WebAPI.Controllers
{
    [ApiController]
    [Route("/api/[controller]/[action]")]
    public class HealthCheckController : ControllerBase
    {
        [HttpGet]
        public bool Check()
        {
            return true;
        }
    }
}
