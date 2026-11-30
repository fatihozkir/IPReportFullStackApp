using Auth.Application.Shared.Abstracts.Commands;
using Auth.Application.Abstracts.Managers;
using Auth.Application.Shared.DTOs.AppUsers.Inputs;
using Auth.Application.Shared.DTOs.AppUsers.Outputs;

namespace Auth.Application.Concretes.Services.Commands
{
    public partial class AppUserCommandAppService : IAppUserCommandAppService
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
