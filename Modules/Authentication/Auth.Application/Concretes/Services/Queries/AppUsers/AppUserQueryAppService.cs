using Auth.Application.Abstracts.Managers;
using Auth.Application.Shared.Abstracts.Queries;
using Auth.Application.Shared.DTOs.AppUsers.Outputs;
using Auth.Core.Entities;
using SharedKernel.Application.Utils.Validations;
using SharedKernel.Security.Services.Passwords.Abstract;

namespace Auth.Application.Concretes.Services.Queries
{
    public partial class AppUserQueryAppService : IAppUserQueryAppService
    {
        private readonly IAppUserManager _appUserManager;
        private readonly IPasswordSecurityService<AppUser> _passwordSecurityService;

        public AppUserQueryAppService(IAppUserManager appUserManager, IPasswordSecurityService<AppUser> passwordSecurityService)
        {
            _appUserManager = appUserManager;
            _passwordSecurityService = passwordSecurityService;
        }
        public async Task<OutputRegisterUserDto?> GetByCredentialsAsync(string email, string password, CancellationToken cancellationToken)
        {
            if (!ValidationRules.IsValidEmail(email)) throw new ArgumentException($"{nameof(email)} data cannot be null empty or whitespace");
            ArgumentException.ThrowIfNullOrWhiteSpace(password);

            var appUser = await _appUserManager.GetByEmailAsync(email, cancellationToken);
            if (appUser == null) return null;

            var isPasswordVerified = _passwordSecurityService.VerifyHashedPassword(appUser, appUser.PasswordHash, password);
            if(!isPasswordVerified) return null;

            var dtoResult = new OutputRegisterUserDto(appUser.Id, appUser.FirstName, appUser.LastName, appUser.Email);
            return dtoResult;
        }

        public async Task<OutputRegisterUserDto?> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            if (id == default || id <= 0) throw new ArgumentOutOfRangeException($"{nameof(id)} data cannot be lower than or equal to 0!");

            var appUser = await _appUserManager.GetByIdAsync(id, cancellationToken);
            if (appUser == null) return null;

            var dtoResult = new OutputRegisterUserDto(appUser.Id, appUser.FirstName, appUser.LastName, appUser.Email);
            return dtoResult;
        }
    }
}
