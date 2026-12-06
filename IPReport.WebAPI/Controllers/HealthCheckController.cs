using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IPReport.WebAPI.Controllers
{
    /// <summary>
    /// API controller which provides the application health check endpoint
    /// </summary>
    [ApiController]
    [Route("/api/[controller]/[action]")]
    [ApiVersionNeutral]
    [AllowAnonymous]
    public class HealthCheckController : ControllerBase
    {
        /// <summary>
        /// Checks whether the API is running
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public bool Check()
        {
            return true;
        }
    }
}
