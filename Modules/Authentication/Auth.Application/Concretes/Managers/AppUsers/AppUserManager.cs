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

        public async Task<AppUser?> GetByEmailAsync(string email, CancellationToken cancellationToken)
        {
            var query = GetQuery();
            var result = await query.FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
            return result;
        }

        public async Task<AppUser?> GetByRefreshTokenHashAsync(string refreshTokenHash, CancellationToken cancellationToken)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(refreshTokenHash);

            return await GetQuery().FirstOrDefaultAsync(x => x.RefreshTokenHash == refreshTokenHash, cancellationToken);
        }
    }
}
