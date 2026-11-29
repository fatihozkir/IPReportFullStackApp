using IPReport.Core.Entities;
using SharedKernel.Application.Managers.Abstracts;

namespace IPReport.Application.Shared.Abstracts.Managers
{
    public partial interface IAppUserManager : IManagerBase<AppUser, long>
    {
        Task<AppUser?> GetByCredentialsAsync(string email, string password, CancellationToken cancellationToken);
    }
}
