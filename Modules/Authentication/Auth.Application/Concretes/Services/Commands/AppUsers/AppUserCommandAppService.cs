using Auth.Application.Shared.Abstracts.Commands;
using Auth.Application.Abstracts.Managers;
using Auth.Application.Shared.DTOs.AppUsers.Inputs;
using Auth.Application.Shared.DTOs.AppUsers.Outputs;
using SharedKernel.Application.Utils.Validations;
using Auth.Core.Entities;
using SharedKernel.Security.Services.Passwords.Abstract;
using Microsoft.EntityFrameworkCore;
using Auth.Application.Shared.Exceptions;

namespace Auth.Application.Concretes.Services.Commands
{
    public partial class AppUserCommandAppService : IAppUserCommandAppService
    {
        private readonly IAppUserManager _appUserManager;
        private readonly IPasswordSecurityService<AppUser> _passwordSecurityService;

        public AppUserCommandAppService(IAppUserManager appUserManager, IPasswordSecurityService<AppUser> passwordSecurityService)
        {
            _appUserManager = appUserManager;
            _passwordSecurityService = passwordSecurityService;
        }

        public async Task<OutputRegisterUserDto> Register(InputRegisterUserDto inputRegisterUserDto, CancellationToken cancellationToken)
        {
            var email = inputRegisterUserDto.Email.Trim();
            var firstName = inputRegisterUserDto.FirstName.TrimStart().TrimEnd();
            var lastName = inputRegisterUserDto.LastName.Trim();
            var password = inputRegisterUserDto.Password.Trim();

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

            var outputResult = new OutputRegisterUserDto(savedUser.Id, savedUser.FirstName, savedUser.LastName, savedUser.Email);
            return outputResult;

        }
    }
}
