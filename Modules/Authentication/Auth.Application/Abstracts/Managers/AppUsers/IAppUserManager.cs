using Auth.Core.Entities;
using SharedKernel.Application.Managers.Abstracts;

namespace Auth.Application.Abstracts.Managers
{
    public partial interface IAppUserManager : IManagerBase<AppUser, long>
    {
        Task<AppUser?> GetByEmailAsync(string email, CancellationToken cancellationToken);
        Task<AppUser?> GetByRefreshTokenHashAsync(string refreshTokenHash, CancellationToken cancellationToken);
    }
}
