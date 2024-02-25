using Domain.Interfaces.Repository;
using Domain.Interfaces;
using Domain;
using Infra.Data.Repository;
using Service.Services;
using Domain.Interfaces.Services;
using Application;
using ApplicationService.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Infra.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Infra.CrossCutting
{
    public static class DependecyInjection
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConection");

            services.AddDbContext<MySqlDbContext>(options =>
            {
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString),
                    b => b.MigrationsAssembly(typeof(MySqlDbContext).Assembly.FullName));
            });

            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            services.AddScoped<IUserRepository, UserRepository>();

            services.AddScoped(typeof(IBaseService<>), typeof(BaseService<>));
            services.AddScoped<IUserService, UserService>();

            services.AddScoped(typeof(IAppServiceBase<>), typeof(AppServiceBase<>));
            services.AddScoped<IUserAppService, UserAppService>();

            return services;
        }
    }
}
