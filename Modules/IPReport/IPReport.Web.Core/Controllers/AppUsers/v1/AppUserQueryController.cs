using IPReport.Application.Shared.Abstracts.Queries;
using Microsoft.AspNetCore.Mvc;

namespace IPReport.Web.Core.Controllers.AppUsers.v1
{
    [ApiController]
    [Route("api/v1/[controller]/[action]")]
    public class AppUserQueryController : ControllerBase
    {
        private readonly IAppUserQueryAppService _appUserQueryAppService;

        public AppUserQueryController(IAppUserQueryAppService appUserQueryAppService)
        {
            _appUserQueryAppService = appUserQueryAppService;
        }

        [HttpGet]
        public async Task<IActionResult> Login(string email, string password, CancellationToken cancellationToken)
        {
            var result = await _appUserQueryAppService.GetByCredentialsAsync(email, password, cancellationToken);
            if (result == null) return NotFound();

            return Ok();
        }
    }
}
