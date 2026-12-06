using Auth.Application.Shared.DTOs.AppUsers.Inputs;
using Auth.Application.Shared.DTOs.AppUsers.Outputs;

namespace Auth.Application.Shared.Abstracts.Commands
{
    /// <summary>
    /// The contract which defines the application level command orchestration for the AppUser type
    /// </summary>
    public partial interface IAppUserCommandAppService
    {
        Task<OutputAppUserDto> Register(InputRegisterUserDto inputRegisterUserDto, CancellationToken cancellationToken);

        /// <summary>
        /// Contract for creating the authentication session of the provided AppUserId
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<OutputAuthorizedAppUserDto> CreateAuthenticationSessionAsync(long userId, CancellationToken cancellationToken);

        /// <summary>
        /// Contract for refreshing the authentication session of the user which has the provided refreshToken parameter value.
        /// </summary>
        /// <param name="refreshToken"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<OutputAuthorizedAppUserDto?> RefreshAuthenticationSessionAsync(string refreshToken, CancellationToken cancellationToken);

        /// <summary>
        /// Contract for revoking the user's authentication session by the provided refreshToken value.
        /// </summary>
        /// <param name="refreshToken"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task RevokeAuthenticationSessionAsync(string? refreshToken, CancellationToken cancellationToken);
    }
}
