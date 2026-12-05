using Auth.Application.Shared.DTOs.AppUsers.Outputs;

namespace Auth.Application.Shared.Abstracts.Queries
{
    /// <summary>
    ///  The contract which defines the application level query orchestration for the AppUser type
    /// </summary>
    public partial interface IAppUserQueryAppService
    {
        /// <summary>
        /// Contract for the querying the AppUser by the provided credentials.
        /// </summary>
        /// <param name="email"></param>
        /// <param name="password"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<OutputAppUserDto?> GetLoginUserByCredentialsAsync(string email, string password, CancellationToken cancellationToken);

        /// <summary>
        /// Contract for the querying the AppUser by the provided AppUser id.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<OutputAppUserDto?> GetByIdAsync(long id, CancellationToken cancellationToken);

    }
}
