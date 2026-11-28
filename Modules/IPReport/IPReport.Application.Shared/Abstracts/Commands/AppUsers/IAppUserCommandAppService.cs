using IPReport.Application.Shared.DTOs.AppUsers.Inputs;
using IPReport.Application.Shared.DTOs.AppUsers.Outputs;

namespace IPReport.Application.Shared.Abstracts.Commands.AppUsers
{
    public interface IAppUserCommandAppService
    {
        Task<OutputAppUserDto> Register(SaveAppUserDto saveAppUserDto,CancellationToken cancellationToken);
    }
}
