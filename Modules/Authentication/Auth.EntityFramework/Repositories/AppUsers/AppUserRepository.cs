using Auth.Core.Entities;
using Auth.EntityFramework.EntityFramework;
using SharedKernel.EntityFramework.Repositories.Concretes;

namespace Auth.EntityFramework.Repositories.AppUsers
{
    public partial class AppUserRepository : RepositoryBase<AppUser, long, AuthAppDbContext>
    {
        public AppUserRepository(AuthAppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
