using Asp.Versioning;
using Auth.Application.Shared.Abstracts.Commands;
using Auth.Application.Shared.Abstracts.Queries;
using Auth.Application.Shared.DTOs.AppUsers.Inputs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SharedKernel.Application.Security.Users;

namespace Auth.Web.Core.Controllers.V1
{
    [ApiController]
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/[controller]/[action]")]
    public class AuthController : ControllerBase
    {
        private readonly IAppUserQueryAppService _appUserQueryAppService;
        private readonly IAppUserCommandAppService _appUserCommandAppService;

        public AuthController(IAppUserQueryAppService appUserQueryAppService, IAppUserCommandAppService appUserCommandAppService, ICurrentUser currentUser)
        {
            _appUserQueryAppService = appUserQueryAppService;
            _appUserCommandAppService = appUserCommandAppService;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] InputLoginUserDto inputLoginUserDto, CancellationToken cancellationToken)
        {
            var result = await _appUserQueryAppService.GetLoginUserByCredentialsAsync(inputLoginUserDto.Email, inputLoginUserDto.Password, cancellationToken);
            if (result == null)
            {
                return Problem(detail: "Invalid email address or password.", title: "Authentication failed", statusCode: StatusCodes.Status401Unauthorized);
            }

            Response.Cookies.Append("refreshToken", result.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = result.RefreshTokenExpiresAtUtc,
                Path = "/api/v1/Auth"
            });
            return Ok(result.LoginResult);

        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] InputRegisterUserDto inputRegisterUserDto, CancellationToken cancellationToken)
        {
            var registerResult = await _appUserCommandAppService.Register(inputRegisterUserDto, cancellationToken);
            if (registerResult == null) return Problem(detail: "User could not be registered", statusCode: StatusCodes.Status500InternalServerError);

            return Ok(registerResult);
        }
    }
}
