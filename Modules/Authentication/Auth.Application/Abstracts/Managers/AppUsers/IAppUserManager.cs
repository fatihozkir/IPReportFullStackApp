using Auth.Core.Entities;
using SharedKernel.Application.Managers.Abstracts;

namespace Auth.Application.Abstracts.Managers
{

    /// <summary>
    /// The contract which defines application level operations for querying and managing AppUser type
    /// </summary>
    public partial interface IAppUserManager : IManagerBase<AppUser, long>
    {
        /// <summary>
        /// Queries the AppUser by the given email address.
        /// </summary>
        /// <param name="email"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<AppUser?> GetByEmailAsync(string email, CancellationToken cancellationToken);

        /// <summary>
        /// Queries the AppUser by the given refreshTokenHash
        /// </summary>
        /// <param name="refreshTokenHash"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<AppUser?> GetByRefreshTokenHashAsync(string refreshTokenHash, CancellationToken cancellationToken);
    }
}
