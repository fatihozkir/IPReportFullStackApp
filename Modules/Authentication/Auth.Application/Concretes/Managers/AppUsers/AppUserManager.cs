using Auth.Application.Abstracts.Managers;
using Auth.Core.Entities;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Application.Managers.Concretes;
using SharedKernel.Core.Repositories.Abstracts;

namespace Auth.Application.Concretes.Managers
{
    /// <summary>
    /// The concrete class which implements the application level operations for querying and managing AppUser type
    /// </summary>
    public partial class AppUserManager : ManagerBase<AppUser, long>, IAppUserManager
    {
        /// <summary>
        /// Constructs the GenericRepository for the AppUser domain entity and the provided primary key.
        /// </summary>
        /// <param name="repositoryBase"></param>
        public AppUserManager(IRepositoryBase<AppUser, long> repositoryBase) : base(repositoryBase)
        {
        }

        /// <summary>
        /// Queries the AppUser by the given email address.
        /// </summary>
        /// <param name="email"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<AppUser?> GetByEmailAsync(string email, CancellationToken cancellationToken)
        {
            var query = GetQuery();
            var result = await query.FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
            return result;
        }

        /// <summary>
        /// Queries the AppUser by the given refreshTokenHash
        /// </summary>
        /// <param name="refreshTokenHash"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<AppUser?> GetByRefreshTokenHashAsync(string refreshTokenHash, CancellationToken cancellationToken)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(refreshTokenHash);

            return await GetQuery().FirstOrDefaultAsync(x => x.RefreshTokenHash == refreshTokenHash, cancellationToken);
        }
    }
}
