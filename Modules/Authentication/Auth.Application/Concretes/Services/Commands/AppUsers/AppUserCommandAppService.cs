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
    /// <summary>
    /// The concrete class which implements the application level command orchestration for the AppUser type
    /// </summary>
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

        /// <summary>
        /// Creates authentication session for the given userId
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public async Task<OutputAuthorizedAppUserDto> CreateAuthenticationSessionAsync(long userId, CancellationToken cancellationToken)
        {
            if (userId <= 0) throw new ArgumentOutOfRangeException($"{nameof(userId)} could not be lower than or equal to 0!");

            var user = await _appUserManager.GetByIdAsync(userId, cancellationToken);

            if (user == null) throw new InvalidOperationException("User could not be found.");

            return await GenerateAndSaveSessionAsync(user, cancellationToken);
        }


        /// <summary>
        /// Refreshes the authentication session of the user who has the provided refreshToken
        /// </summary>
        /// <param name="refreshToken"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<OutputAuthorizedAppUserDto?> RefreshAuthenticationSessionAsync(string refreshToken, CancellationToken cancellationToken)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(refreshToken);

            var refreshTokenHash = _tokenService.HashRefreshToken(refreshToken);

            var user = await _appUserManager.GetByRefreshTokenHashAsync(refreshTokenHash, cancellationToken);
            if (user == null || user.RefreshTokenExpiresAtUtc == null || user.RefreshTokenExpiresAtUtc <= DateTimeOffset.UtcNow) return null;

            var result = await GenerateAndSaveSessionAsync(user, cancellationToken);
            return result;
        }

        /// <summary>
        /// Creates a new AppUser by the given input payload
        /// </summary>
        /// <param name="inputRegisterUserDto"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="UserAlreadyRegisteredException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public async Task<OutputAppUserDto> Register(InputRegisterUserDto inputRegisterUserDto, CancellationToken cancellationToken)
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

            var outputResult = new OutputAppUserDto(savedUser.Id, savedUser.FirstName, savedUser.LastName, savedUser.Email);
            return outputResult;

        }

        /// <summary>
        /// Revokes the authentication session of the user who has the provided refreshToken
        /// </summary>
        /// <param name="refreshToken"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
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

        /// <summary>
        /// Helper method which generates and saves the session of the given AppUser.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        private async Task<OutputAuthorizedAppUserDto> GenerateAndSaveSessionAsync(AppUser user, CancellationToken cancellationToken)
        {
            var accessToken = _tokenService.GenerateAccessToken(user.Id.ToString(), user.Email);

            var refreshToken = _tokenService.GenerateRefreshToken();

            user.RefreshTokenHash = refreshToken.TokenHash;
            user.RefreshTokenExpiresAtUtc = refreshToken.ExpiresAtUtc;

            await _appUserManager.UpdateAsync(user, cancellationToken);

            var outputUser = new OutputAppUserDto(user.Id, user.FirstName, user.LastName, user.Email);

            return new OutputAuthorizedAppUserDto(outputUser, accessToken.Token, accessToken.ExpiresAtUtc, refreshToken.Token, refreshToken.ExpiresAtUtc);
        }
    }
}
