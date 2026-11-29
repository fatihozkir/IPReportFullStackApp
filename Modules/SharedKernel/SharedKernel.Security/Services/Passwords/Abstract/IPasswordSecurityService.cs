using Microsoft.AspNetCore.Identity;

namespace SharedKernel.Security.Services.Passwords.Abstract
{
    public interface IPasswordSecurityService<TUser> where TUser : class
    {
        public string HashPassword(TUser user, string password);
        public bool VerifyHashedPassword(TUser user, string hashedPassword, string plainPassword);
    }
}
