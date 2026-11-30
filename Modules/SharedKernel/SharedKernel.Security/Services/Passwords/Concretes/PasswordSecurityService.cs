using Microsoft.AspNetCore.Identity;
using SharedKernel.Security.Services.Passwords.Abstract;

namespace SharedKernel.Security.Services.Passwords.Concretes
{
    internal sealed class PasswordSecurityService<TUser> : IPasswordSecurityService<TUser> where TUser : class
    {
        private readonly IPasswordHasher<TUser> _passwordHasher;
        public PasswordSecurityService(IPasswordHasher<TUser> passwordHasher)
        {
            _passwordHasher = passwordHasher;
        }

        public string HashPassword(TUser user, string password)
        {
            ValidateParameters(user, password);
            return _passwordHasher.HashPassword(user, password);
        }

        public bool VerifyHashedPassword(TUser user, string hashedPassword, string plainPassword)
        {
            ValidateParameters(user, plainPassword);
            if (string.IsNullOrWhiteSpace(hashedPassword)) throw new ArgumentNullException($"{nameof(hashedPassword)} cannot bne null empty or whitespace!");

            var result = _passwordHasher.VerifyHashedPassword(user, hashedPassword, plainPassword);
            return result == PasswordVerificationResult.Success;
        }

        private void ValidateParameters(TUser user, string password)
        {
            if (user == null) throw new ArgumentNullException($"{nameof(user)} cannot be null!");
            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException($"{nameof(password)} cannot be null empty or whitespace!");
        }
    }
}
