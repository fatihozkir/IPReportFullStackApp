using IPReport.Application.Shared.DTOs.AppUsers.Outputs;

namespace IPReport.Application.Shared.Abstracts.Queries.AppUsers
{
    public interface IAppUserQueryAppService
    {
        Task<OutputAppUserDto?> GetByCredentialsAsync(string email, string password, CancellationToken cancellationToken);

        Task<OutputAppUserDto?> GetByIdAsync(long id, CancellationToken cancellationToken);
    }
}
