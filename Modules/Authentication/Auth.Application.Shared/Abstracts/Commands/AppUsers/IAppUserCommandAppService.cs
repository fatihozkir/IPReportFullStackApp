using Auth.Application.Shared.DTOs.AppUsers.Inputs;
using Auth.Application.Shared.DTOs.AppUsers.Outputs;

namespace Auth.Application.Shared.Abstracts.Commands
{
    public partial interface IAppUserCommandAppService
    {
        Task<OutputAppUserDto> Register(SaveAppUserDto saveAppUserDto, CancellationToken cancellationToken);
    }
}
