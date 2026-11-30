using Auth.Application.Abstracts.Managers;
using Auth.Core.Entities;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Application.Managers.Concretes;
using SharedKernel.Core.Repositories.Abstracts;

namespace Auth.Application.Concretes.Managers
{
    public partial class AppUserManager : ManagerBase<AppUser, long>, IAppUserManager
    {
        public AppUserManager(IRepositoryBase<AppUser, long> repositoryBase) : base(repositoryBase)
        {
        }

        public async Task<AppUser?> GetByCredentialsAsync(string email, string passwordHash, CancellationToken cancellationToken)
        {
            var query = GetQuery();
            var result = await query.FirstOrDefaultAsync(
                x => x.Email == email && x.PasswordHash == passwordHash,
                cancellationToken);

            return result;
        }
    }
}
