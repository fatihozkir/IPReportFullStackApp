using Auth.Core.Entities;
using Auth.EntityFramework.EntityFramework;
using Auth.EntityFramework.Repositories.AppUsers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SharedKernel.Core.Repositories.Abstracts;

namespace Auth.EntityFramework.Extensions;

public static class AuthAppDbContextExtension
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddAuthDbContext(string connectionString)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

            services.AddDbContext<AuthAppDbContext>(options => options.UseMySQL(connectionString));

            return services;
        }

        public IServiceCollection AddAuthRepositoryDependencies()
        {
            services.AddScoped(typeof(IRepositoryBase<AppUser, long>), typeof(AppUserRepository));
           
            return services;
        }
    }

}
