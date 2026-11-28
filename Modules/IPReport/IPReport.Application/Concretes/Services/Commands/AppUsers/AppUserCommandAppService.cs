using IPReport.Application.Shared.Abstracts.Commands.AppUsers;
using IPReport.Application.Shared.Abstracts.Managers.AppUsers;
using IPReport.Application.Shared.DTOs.AppUsers.Inputs;
using IPReport.Application.Shared.DTOs.AppUsers.Outputs;

namespace IPReport.Application.Concretes.Services.Commands
{
    public class AppUserCommandAppService : IAppUserCommandAppService
    {
        private readonly IAppUserManager _appUserManager;

        public AppUserCommandAppService(IAppUserManager appUserManager)
        {
            _appUserManager = appUserManager;
        }

        public async Task<OutputAppUserDto> Register(SaveAppUserDto saveAppUserDto, CancellationToken cancellationToken)
        {
            return null;
        }
    }
}
