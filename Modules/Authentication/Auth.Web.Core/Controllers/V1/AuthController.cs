using Asp.Versioning;
using Auth.Application.Shared.Abstracts.Commands;
using Auth.Application.Shared.Abstracts.Queries;
using Auth.Application.Shared.DTOs.AppUsers.Inputs;
using Auth.Application.Shared.DTOs.AppUsers.Outputs.Delegates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Auth.Web.Core.Controllers.V1
{
    /// <summary>
    /// API controller which exposes the Authentication module endpoints
    /// </summary>
    [ApiController]
    [ApiVersion(1.0)]
    [Route("api/v{version:apiVersion}/[controller]/[action]")]
    public class AuthController : ControllerBase
    {
        private const string REFRESH_TOKEN_KEY = "refreshToken";
        private const string COOKIE_PATH = "/api/v1/Auth";

        private readonly IAppUserQueryAppService _appUserQueryAppService;
        private readonly IAppUserCommandAppService _appUserCommandAppService;
       

        public AuthController(IAppUserQueryAppService appUserQueryAppService, IAppUserCommandAppService appUserCommandAppService)
        {
            _appUserQueryAppService = appUserQueryAppService;
            _appUserCommandAppService = appUserCommandAppService;
        }

        /// <summary>
        /// Authenticates the user and creates an authentication session
        /// </summary>
        /// <param name="inputLoginUserDto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] InputLoginUserDto inputLoginUserDto, CancellationToken cancellationToken)
        {
            var user = await _appUserQueryAppService.GetLoginUserByCredentialsAsync(inputLoginUserDto.Email, inputLoginUserDto.Password, cancellationToken);

            if (user == null) return Problem(detail: "Invalid email address or password.", title: "Authentication failed", statusCode: StatusCodes.Status401Unauthorized);

            var authorizedUser = await _appUserCommandAppService.CreateAuthenticationSessionAsync(user.Id, cancellationToken);

            Response.Cookies.Append(REFRESH_TOKEN_KEY, authorizedUser.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = authorizedUser.RefreshTokenExpiresAtUtc,
                Path = COOKIE_PATH
            });

            var response = new LoginResultDto(authorizedUser.User.Id, authorizedUser.User.FirstName, authorizedUser.User.LastName, authorizedUser.AccessToken, authorizedUser.AccessTokenExpiresAtUtc);

            return Ok(response);

        }

        /// <summary>
        /// Registers a new user
        /// </summary>
        /// <param name="inputRegisterUserDto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] InputRegisterUserDto inputRegisterUserDto, CancellationToken cancellationToken)
        {
            var registerResult = await _appUserCommandAppService.Register(inputRegisterUserDto, cancellationToken);
            if (registerResult == null) return Problem(detail: "User could not be registered", statusCode: StatusCodes.Status500InternalServerError);

            return Ok(registerResult);
        }

        /// <summary>
        /// Revokes the current authentication session
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Logout(CancellationToken cancellationToken)
        {
            Request.Cookies.TryGetValue(REFRESH_TOKEN_KEY, out var refreshToken);

            await _appUserCommandAppService.RevokeAuthenticationSessionAsync(refreshToken, cancellationToken);

            Response.Cookies.Delete(REFRESH_TOKEN_KEY, new CookieOptions
            {
                Path = COOKIE_PATH,
                Secure = true,
                HttpOnly = true,
                SameSite = SameSiteMode.Strict
            });

            return NoContent();
        }

        /// <summary>
        /// Rotates the refresh token and creates a new authentication session
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh(CancellationToken cancellationToken)
        {
            if (!Request.Cookies.TryGetValue(REFRESH_TOKEN_KEY, out var refreshToken) || string.IsNullOrWhiteSpace(refreshToken)) return Unauthorized();

            var result = await _appUserCommandAppService.RefreshAuthenticationSessionAsync(refreshToken, cancellationToken);

            if (result == null)
            {
                Response.Cookies.Delete(REFRESH_TOKEN_KEY, new CookieOptions
                {
                    Path = COOKIE_PATH,
                    Secure = true,
                    HttpOnly = true,
                    SameSite = SameSiteMode.Strict
                });

                return Unauthorized();
            }

            Response.Cookies.Append(REFRESH_TOKEN_KEY, result.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = result.RefreshTokenExpiresAtUtc,
                Path = COOKIE_PATH
            });

            var response = new LoginResultDto(result.User.Id, result.User.FirstName, result.User.LastName, result.AccessToken, result.AccessTokenExpiresAtUtc);
            return Ok(response);
        }
    }
}
