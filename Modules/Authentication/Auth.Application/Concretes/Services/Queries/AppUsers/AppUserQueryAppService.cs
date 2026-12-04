using Auth.Application.Abstracts.Managers;
using Auth.Application.Shared.Abstracts.Queries;
using Auth.Application.Shared.DTOs.AppUsers.Outputs;
using Auth.Application.Shared.DTOs.AppUsers.Outputs.Delegates;
using Auth.Core.Entities;
using SharedKernel.Application.Utils.Validations;
using SharedKernel.Security.Services.Passwords.Abstract;
using SharedKernel.Security.Services.Tokens.Abstracts;

namespace Auth.Application.Concretes.Services.Queries
{
    public partial class AppUserQueryAppService : IAppUserQueryAppService
    {
        private readonly IAppUserManager _appUserManager;
        private readonly IPasswordSecurityService<AppUser> _passwordSecurityService;
        private readonly ITokenService _tokenService;

        public AppUserQueryAppService(IAppUserManager appUserManager, IPasswordSecurityService<AppUser> passwordSecurityService, ITokenService tokenService)
        {
            _appUserManager = appUserManager;
            _passwordSecurityService = passwordSecurityService;
            _tokenService = tokenService;
        }
        public async Task<OutputLoginResultDto?> GetLoginUserByCredentialsAsync(string email, string password, CancellationToken cancellationToken)
        {
            if (!ValidationRules.IsValidEmail(email)) throw new ArgumentException($"{nameof(email)} data cannot be null empty or whitespace");
            ArgumentException.ThrowIfNullOrWhiteSpace(password);

            var appUser = await _appUserManager.GetByEmailAsync(email, cancellationToken);
            if (appUser == null) return null;

            var isPasswordVerified = _passwordSecurityService.VerifyHashedPassword(appUser, appUser.PasswordHash, password);
            if (!isPasswordVerified) return null;

            var accessToken = _tokenService.GenerateAccessToken(appUser.Id.ToString(), appUser.Email);
            var refreshToken = _tokenService.GenerateRefreshToken();

            appUser.RefreshTokenHash = refreshToken.TokenHash;
            appUser.RefreshTokenExpiresAtUtc = refreshToken.ExpiresAtUtc;
            await _appUserManager.UpdateAsync(appUser, cancellationToken);

            var loginResult = new LoginResultDto(appUser.Id, appUser.FirstName, appUser.LastName, accessToken.Token, accessToken.ExpiresAtUtc);
            var dtoResult = new OutputLoginResultDto(loginResult, refreshToken.Token, refreshToken.ExpiresAtUtc);
            return dtoResult;
        }

        public async Task<OutputUserDto?> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            if (id == default || id <= 0) throw new ArgumentOutOfRangeException($"{nameof(id)} data cannot be lower than or equal to 0!");

            var appUser = await _appUserManager.GetByIdAsync(id, cancellationToken);
            if (appUser == null) return null;

            var dtoResult = new OutputUserDto(appUser.Id, appUser.FirstName, appUser.LastName, appUser.Email);
            return dtoResult;
        }
    }
}
