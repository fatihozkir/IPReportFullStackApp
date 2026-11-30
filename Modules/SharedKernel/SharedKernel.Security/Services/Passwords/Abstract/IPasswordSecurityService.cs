namespace SharedKernel.Security.Services.Passwords.Abstract
{
    public interface IPasswordSecurityService<TUser> where TUser : class
    {
        string HashPassword(TUser user, string password);
        bool VerifyHashedPassword(TUser user, string hashedPassword, string plainPassword);
    }
}
