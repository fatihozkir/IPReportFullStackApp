using Auth.Core.Entities;
using Auth.EntityFramework.EntityFramework;
using Auth.EntityFramework.Repositories.AppUsers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Core.Repositories.Abstracts;

namespace Auth.EntityFramework.Extensions;

/// <summary>
/// Authentication module's IServiceCollection extension
/// </summary>
public static class AuthAppDbContextExtension
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Adds the database context dependency to the service collection
        /// </summary>
        /// <param name="connectionString"></param>
        /// <returns>The configured service collection.</returns>
        public IServiceCollection AddAuthDbContext(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            services.AddDbContext<AuthAppDbContext>(options => options.UseMySQL(connectionString));

            return services;
        }

        /// <summary>
        /// Adds the Authentication repository dependencies to the service collection.
        /// </summary>
        /// <returns>The configured service collection.</returns>
        public IServiceCollection AddAuthRepositoryDependencies()
        {
            services.AddScoped(typeof(IRepositoryBase<AppUser, long>), typeof(AppUserRepository));
           
            return services;
        }
    }

}
