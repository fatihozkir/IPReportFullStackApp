using IPReport.Application.Shared.Abstracts.Managers.AppUsers;
using IPReport.Application.Shared.Abstracts.Queries.AppUsers;
using IPReport.Application.Shared.DTOs.AppUsers.Outputs;
using SharedKernel.Application.Utils.Validations;

namespace IPReport.Application.Concretes.Services.Queries
{
    public class AppUserQueryAppService : IAppUserQueryAppService
    {
        private readonly IAppUserManager _appUserManager;

        public AppUserQueryAppService(IAppUserManager appUserManager)
        {
            _appUserManager = appUserManager;
        }
        public async Task<OutputAppUserDto?> GetByCredentialsAsync(string email, string password, CancellationToken cancellationToken)
        {
            if (ValidationRules.IsValidEmail(email)) throw new ArgumentException($"{nameof(email)} data cannot be null empty or whitespace");
            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException($"{nameof(password)} data cannot be null empty or whitespace");

            var appUser = await _appUserManager.GetByCredentialsAsync(email, password, cancellationToken);
            if (appUser == null) return null;

            var dtoResult = new OutputAppUserDto(appUser.Id, appUser.FirstName, appUser.LastName, appUser.Email);
            return dtoResult;
        }

        public async Task<OutputAppUserDto?> GetByIdAsync(long id, CancellationToken cancellationToken)
        {
            if (id == default || id <= 0) throw new ArgumentOutOfRangeException($"{nameof(id)} data cannot be lower than or equal to 0!");

            var appUser = await _appUserManager.GetByIdAsync(id,cancellationToken);
            if (appUser == null) return null;

            var dtoResult = new OutputAppUserDto(appUser.Id, appUser.FirstName, appUser.LastName, appUser.Email);
            return dtoResult;
        }
    }
}
