using DS.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DS.Persistence
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DSDatabase");
            services.AddDbContext<DSDbContext>(options =>
            {
                options.UseNpgsql(connectionString);
            });
            services.AddScoped<IDSDbContext>(provider => provider.GetRequiredService<DSDbContext>());
            return services;
        }
    }
}
