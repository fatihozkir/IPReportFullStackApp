using Auth.Application.Shared.DTOs.AppUsers.Inputs;
using Auth.Application.Shared.DTOs.AppUsers.Outputs;

namespace Auth.Application.Shared.Abstracts.Commands
{
    public partial interface IAppUserCommandAppService
    {
        Task<OutputUserDto> Register(InputRegisterUserDto inputRegisterUserDto, CancellationToken cancellationToken);
        Task<OutputAuthorizedUserDto> CreateAuthenticationSessionAsync(long userId, CancellationToken cancellationToken);
        Task<OutputAuthorizedUserDto?> RefreshAuthenticationSessionAsync(string refreshToken, CancellationToken cancellationToken);
        Task RevokeAuthenticationSessionAsync(string? refreshToken, CancellationToken cancellationToken);
    }
}
