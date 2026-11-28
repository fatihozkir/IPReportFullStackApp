using IPReport.Application.Shared.Abstracts.Managers.AppUsers;
using IPReport.Core.Entities;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Application.Managers.Concretes;
using SharedKernel.Core.Repositories.Abstracts;

namespace IPReport.Application.Concretes.Managers
{
    public class AppUserManager : ManagerBase<AppUser, long>, IAppUserManager
    {
        public AppUserManager(IRepositoryBase<AppUser, long> repositoryBase) : base(repositoryBase)
        {

        }

        public async Task<AppUser?> GetByCredentialsAsync(string email, string password, CancellationToken cancellationToken)
        {
            var query = GetQuery();
            var result = await query.FirstOrDefaultAsync(x => x.Email == email && x.PasswordHash == password, cancellationToken);

            return result;
        }
    }
}
