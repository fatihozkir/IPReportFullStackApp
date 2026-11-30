using Auth.Application.Shared.DTOs.AppUsers.Outputs;

namespace Auth.Application.Shared.Abstracts.Queries
{
    public partial interface IAppUserQueryAppService
    {
        Task<OutputAppUserDto?> GetByCredentialsAsync(string email, string password, CancellationToken cancellationToken);

        Task<OutputAppUserDto?> GetByIdAsync(long id, CancellationToken cancellationToken);
    }
}
