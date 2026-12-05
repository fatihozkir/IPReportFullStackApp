using Auth.Application.Abstracts.Managers;
using Auth.Application.Shared.Abstracts.Queries;
using Auth.Application.Shared.DTOs.AppUsers.Outputs;
using Auth.Core.Entities;
using SharedKernel.Application.Utils.Validations;
using SharedKernel.Security.Services.Passwords.Abstract;

namespace Auth.Application.Concretes.Services.Queries
{
    /// <summary>
    /// The concrete class which implements the application level query orchestration for the AppUser type
    /// </summary>
    public partial class AppUserQueryAppService : IAppUserQueryAppService
    {
        private readonly IAppUserManager _appUserManager;
        private readonly IPasswordSecurityService<AppUser> _passwordSecurityService;

        public AppUserQueryAppService(IAppUserManager appUserManager, IPasswordSecurityService<AppUser> passwordSecurityService)
        {
            _appUserManager = appUserManager;
            _passwordSecurityService = passwordSecurityService;
        }

        /// <summary>
        /// Gets the AppUser by the provided credentials
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<OutputAppUserDto?> GetLoginUserByCredentialsAsync(string email, string password, CancellationToken cancellationToken)
        {
            if (!ValidationRules.IsValidEmail(email)) throw new ArgumentException($"{nameof(email)} data cannot be null empty or whitespace");
            ArgumentException.ThrowIfNullOrWhiteSpace(password);

            var appUser = await _appUserManager.GetByEmailAsync(email, cancellationToken);
            if (appUser == null) return null;

            var isPasswordVerified = _passwordSecurityService.VerifyHashedPassword(appUser, appUser.PasswordHash, password);
            if (!isPasswordVerified) return null;

            var dtoResult = new OutputAppUserDto(appUser.Id, appUser.FirstName, appUser.LastName, appUser.Email);
            return dtoResult;
        }

        /// <summary>
        /// Gets the AppUser by the provided AppUser id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public async Task<OutputAppUserDto?> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            if (id == default || id <= 0) throw new ArgumentOutOfRangeException($"{nameof(id)} data cannot be lower than or equal to 0!");

            var appUser = await _appUserManager.GetByIdAsync(id, cancellationToken);
            if (appUser == null) return null;

            var dtoResult = new OutputAppUserDto(appUser.Id, appUser.FirstName, appUser.LastName, appUser.Email);
            return dtoResult;
        }
    }
}
