using DS.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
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
                options.UseNpgsql(connectionString)
                       .UseSnakeCaseNamingConvention()
                       // Product/AgeCategory soft delete filtri bor, bog'liq jadvallarda yo'q.
                       // Ishlatilayotgan kategoriya o'chirilmaydi (409), o'chirilgan mahsulot kerak bo'lsa IgnoreQueryFilters().
                       .ConfigureWarnings(w => w.Ignore(CoreEventId.PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning));
            });
            services.AddScoped<IDSDbContext>(provider => provider.GetRequiredService<DSDbContext>());
            return services;
        }
    }
}