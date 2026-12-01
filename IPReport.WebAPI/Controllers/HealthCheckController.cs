using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IPReport.WebAPI.Controllers
{
    [ApiController]
    [Route("/api/[controller]/[action]")]
    [ApiVersionNeutral]
    [AllowAnonymous]
    public class HealthCheckController : ControllerBase
    {
        [HttpGet]
        public bool Check()
        {
            return true;
        }
    }
}
