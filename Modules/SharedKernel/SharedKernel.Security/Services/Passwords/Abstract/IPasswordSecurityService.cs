namespace SharedKernel.Security.Services.Passwords.Abstract
{
    /// <summary>
    /// The contract which defines the password hashing and verification operations
    /// </summary>
    /// <typeparam name="TUser"></typeparam>
    public interface IPasswordSecurityService<TUser> where TUser : class
    {
        /// <summary>
        /// Contract for hashing the provided password for the user.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        string HashPassword(TUser user, string password);

        /// <summary>
        /// Contract for verifying the provided plain password against the password hash.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="hashedPassword"></param>
        /// <param name="plainPassword"></param>
        /// <returns></returns>
        bool VerifyHashedPassword(TUser user, string hashedPassword, string plainPassword);
    }
}
