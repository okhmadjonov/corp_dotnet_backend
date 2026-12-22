using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DS.Persistence
{
    public class DbInitializer
    {
        // dotnet run --project DS.WebApi/DS.WebApi.csproj seed
        // Rollar, super admin, jinslar, fasllar — Identity bosqichida yoziladi
        public static async Task RunSeed(IConfiguration configuration, IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<DSDbContext>();
            await context.SaveChangesAsync();
        }
    }
}
