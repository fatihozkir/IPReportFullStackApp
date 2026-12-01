using Asp.Versioning;
using Auth.Application.Shared.Abstracts.Commands;
using Auth.Application.Shared.Abstracts.Queries;
using Auth.Application.Shared.DTOs.AppUsers.Inputs;
using Auth.Application.Shared.DTOs.AppUsers.Outputs;
using Auth.Application.Shared.Exceptions;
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
        private readonly ICurrentUser _currentUser;


        public AuthController(IAppUserQueryAppService appUserQueryAppService, IAppUserCommandAppService appUserCommandAppService, ICurrentUser currentUser)
        {
            _appUserQueryAppService = appUserQueryAppService;
            _appUserCommandAppService = appUserCommandAppService;
            _currentUser = currentUser;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] InputLoginUserDto inputLoginUserDto, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _appUserQueryAppService.GetLoginUserByCredentialsAsync(inputLoginUserDto.Email, inputLoginUserDto.Password, cancellationToken);
                if (result == null)
                {
                    return Unauthorized(new ProblemDetails
                    {
                        Status = StatusCodes.Status401Unauthorized,
                        Title = "Authentication failed",
                        Detail = "Invalid email address or password."
                    });
                }
                return Ok(result);

            }
            catch (ArgumentException ex)
            {
                return UnprocessableEntity(ex.Message);
            }

        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] InputRegisterUserDto inputRegisterUserDto, CancellationToken cancellationToken)
        {
            try
            {
                var registerResult = await _appUserCommandAppService.Register(inputRegisterUserDto, cancellationToken);
                if (registerResult == null) return Problem(detail: "User could not be registered", statusCode: StatusCodes.Status500InternalServerError);

                return Ok(registerResult);
            }
            catch (UserAlreadyRegisteredException ex)
            {
                return Conflict(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Registration conflicted",
                    Detail = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return Problem(detail: ex.Message, statusCode: StatusCodes.Status500InternalServerError);
            }
            catch (ArgumentException ex)
            {
                return UnprocessableEntity(new { message = ex.Message });
            }
        }
    }
}
