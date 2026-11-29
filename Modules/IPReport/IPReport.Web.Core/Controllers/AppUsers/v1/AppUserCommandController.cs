using Asp.Versioning;
using IPReport.Application.Shared.Abstracts.Commands;
using IPReport.Application.Shared.DTOs.AppUsers.Inputs;
using Microsoft.AspNetCore.Mvc;

namespace IPReport.Web.Core.Controllers.AppUsers.v1
{
    [ApiController]
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/[controller]/[action]")]
    public class AppUserCommandController : ControllerBase
    {
        private readonly IAppUserCommandAppService _appUserCommandAppService;

        public AppUserCommandController(IAppUserCommandAppService appUserCommandAppService)
        {
            _appUserCommandAppService = appUserCommandAppService;
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] SaveAppUserDto saveAppUserDto, CancellationToken cancellationToken)
        {
            return Ok();
        }
    }
}
