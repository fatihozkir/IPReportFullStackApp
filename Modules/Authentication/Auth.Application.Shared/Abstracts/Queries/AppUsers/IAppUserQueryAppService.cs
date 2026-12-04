using Auth.Application.Shared.DTOs.AppUsers.Outputs;
using Auth.Application.Shared.DTOs.AppUsers.Outputs.Delegates;

namespace Auth.Application.Shared.Abstracts.Queries
{
    public partial interface IAppUserQueryAppService
    {
        Task<OutputLoginResultDto?> GetLoginUserByCredentialsAsync(string email, string password, CancellationToken cancellationToken);

        Task<OutputUserDto?> GetByIdAsync(long id, CancellationToken cancellationToken);

    }
}
