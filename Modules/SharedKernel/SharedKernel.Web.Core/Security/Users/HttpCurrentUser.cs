using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.JsonWebTokens;
using SharedKernel.Application.Security.Users;
using System.Globalization;
using System.Security.Claims;

namespace SharedKernel.Web.Core.Security.Users
{
    /// <summary>
    /// The concrete class which provides the current authenticated user information from the HTTP context
    /// </summary>
    internal sealed class HttpCurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpCurrentUser(IHttpContextAccessor httpContextAccessor)
        {
            ArgumentNullException.ThrowIfNull(httpContextAccessor);

            _httpContextAccessor = httpContextAccessor;
        }

        public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated == true;

        public long UserId
        {
            get
            {
                if (!IsAuthenticated)
                {
                    throw new UnauthorizedAccessException("This request is not authenticated.");
                }

                var subject = _httpContextAccessor.HttpContext!.User.FindFirstValue(JwtRegisteredClaimNames.Sub);

                var isValidUserId = long.TryParse(subject, out var userId);

                if (!isValidUserId || userId <= 0)
                {
                    throw new UnauthorizedAccessException("The access token does not contain a valid user identifier.");
                }

                return userId;
            }
        }
    }
}
