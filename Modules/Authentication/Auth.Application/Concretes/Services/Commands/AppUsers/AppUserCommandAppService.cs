using Auth.Application.Abstracts.Managers;
using Auth.Application.Shared.Abstracts.Commands;
using Auth.Application.Shared.DTOs.AppUsers.Inputs;
using Auth.Application.Shared.DTOs.AppUsers.Outputs;
using Auth.Core.Entities;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Application.Exceptions;
using SharedKernel.Application.Utils.Validations;
using SharedKernel.Security.Services.Passwords.Abstract;
using SharedKernel.Security.Services.Tokens.Abstracts;

namespace Auth.Application.Concretes.Services.Commands
{
    public partial class AppUserCommandAppService : IAppUserCommandAppService
    {
        private readonly IAppUserManager _appUserManager;
        private readonly IPasswordSecurityService<AppUser> _passwordSecurityService;
        private readonly ITokenService _tokenService;

        public AppUserCommandAppService(IAppUserManager appUserManager, IPasswordSecurityService<AppUser> passwordSecurityService, ITokenService tokenService)
        {
            _appUserManager = appUserManager;
            _passwordSecurityService = passwordSecurityService;
            _tokenService = tokenService;
        }

        public async Task<OutputAuthorizedUserDto> CreateAuthenticationSessionAsync(long userId, CancellationToken cancellationToken)
        {
            if (userId <= 0) throw new ArgumentOutOfRangeException($"{nameof(userId)} could not be lower than or equal to 0!");

            var user = await _appUserManager.GetByIdAsync(userId, cancellationToken);

            if (user == null) throw new InvalidOperationException("User could not be found.");

            return await GenerateAndSaveSessionAsync(user, cancellationToken);
        }

        public async Task<OutputAuthorizedUserDto?> RefreshAuthenticationSessionAsync(string refreshToken, CancellationToken cancellationToken)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(refreshToken);

            var refreshTokenHash = _tokenService.HashRefreshToken(refreshToken);

            var user = await _appUserManager.GetByRefreshTokenHashAsync(refreshTokenHash, cancellationToken);
            if (user == null || user.RefreshTokenExpiresAtUtc == null || user.RefreshTokenExpiresAtUtc <= DateTimeOffset.UtcNow) return null;

            var result = await GenerateAndSaveSessionAsync(user, cancellationToken);
            return result;
        }

        public async Task<OutputUserDto> Register(InputRegisterUserDto inputRegisterUserDto, CancellationToken cancellationToken)
        {
            var email = inputRegisterUserDto.Email.Trim();
            var firstName = inputRegisterUserDto.FirstName.TrimStart().TrimEnd();
            var lastName = inputRegisterUserDto.LastName.Trim();
            var password = inputRegisterUserDto.Password;

            if (!ValidationRules.IsValidEmail(email)) throw new ArgumentException($"{nameof(email)} is not a valid email address. Inputted email address:{email}");
            ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
            ArgumentException.ThrowIfNullOrWhiteSpace(lastName);
            ArgumentException.ThrowIfNullOrWhiteSpace(password);


            var query = _appUserManager.GetQuery();
            var isRegisteredUser = await query.AnyAsync(x => x.Email == email, cancellationToken);
            if (isRegisteredUser) throw new UserAlreadyRegisteredException(email);

            var appUser = new AppUser()
            {
                Email = email,
                FirstName = firstName,
                LastName = lastName,
            };

            var hashedPassword = _passwordSecurityService.HashPassword(appUser, password);
            appUser.PasswordHash = hashedPassword;

            var savedUser = await _appUserManager.InsertAsync(appUser, cancellationToken);
            if (savedUser == null) throw new InvalidOperationException("User could not be saved. Please get in touch with the system admin");

            var outputResult = new OutputUserDto(savedUser.Id, savedUser.FirstName, savedUser.LastName, savedUser.Email);
            return outputResult;

        }

        public async Task RevokeAuthenticationSessionAsync(string? refreshToken, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken)) return;

            var refreshTokenHash = _tokenService.HashRefreshToken(refreshToken);
            var user = await _appUserManager.GetByRefreshTokenHashAsync(refreshTokenHash, cancellationToken);

            if (user == null) return;

            user.RefreshTokenHash = null;
            user.RefreshTokenExpiresAtUtc = null;

            await _appUserManager.UpdateAsync(user, cancellationToken);
        }

        private async Task<OutputAuthorizedUserDto> GenerateAndSaveSessionAsync(AppUser user, CancellationToken cancellationToken)
        {
            var accessToken = _tokenService.GenerateAccessToken(user.Id.ToString(), user.Email);

            var refreshToken = _tokenService.GenerateRefreshToken();

            user.RefreshTokenHash = refreshToken.TokenHash;
            user.RefreshTokenExpiresAtUtc = refreshToken.ExpiresAtUtc;

            await _appUserManager.UpdateAsync(user, cancellationToken);

            var outputUser = new OutputUserDto(user.Id, user.FirstName, user.LastName, user.Email);

            return new OutputAuthorizedUserDto(outputUser, accessToken.Token, accessToken.ExpiresAtUtc, refreshToken.Token, refreshToken.ExpiresAtUtc);
        }
    }
}
