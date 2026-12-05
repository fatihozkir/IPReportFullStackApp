using Auth.Core.Entities;
using Auth.EntityFramework.EntityFramework;
using SharedKernel.EntityFramework.Repositories.Concretes;

namespace Auth.EntityFramework.Repositories.AppUsers
{
    /// <summary>
    /// The concrete Entity Framework repository which manages AppUser persistence through the AuthAppDbContext.
    /// </summary>
    public partial class AppUserRepository : RepositoryBase<AppUser, long, AuthAppDbContext>
    {
        /// <summary>
        /// Constructs the repository for the AppUser entity with the provided AuthAppDbContext.
        /// </summary>
        /// <param name="dbContext"></param>
        public AppUserRepository(AuthAppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
