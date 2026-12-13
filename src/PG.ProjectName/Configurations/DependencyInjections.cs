using PG.ProjectName.Repositories;
using PG.ProjectName.Repositories.Interfaces;
using PG.ProjectName.Services;
using PG.ProjectName.Services.Interfaces;

namespace PG.ProjectName.Configurations
{
    public static class DependencyInjections
    {
        public static IServiceCollection ServiceCollection(this IServiceCollection services)
        {
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IValidationService, ValidationService>();

            return services;
        }
    }
}
