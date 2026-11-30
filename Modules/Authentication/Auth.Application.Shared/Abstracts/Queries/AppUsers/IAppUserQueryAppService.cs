using Auth.Application.Shared.DTOs.AppUsers.Outputs;

namespace Auth.Application.Shared.Abstracts.Queries
{
    public partial interface IAppUserQueryAppService
    {
        Task<OutputRegisterUserDto?> GetByCredentialsAsync(string email, string password, CancellationToken cancellationToken);

        Task<OutputRegisterUserDto?> GetByIdAsync(long id, CancellationToken cancellationToken);
    }
}
