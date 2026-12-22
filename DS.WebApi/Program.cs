using DS.Persistence;
using Serilog;
using Serilog.Events;

namespace DS.WebApi
{
    public class Program
    {
        // dotnet ef migrations add <name> --project DS.Persistence/DS.Persistence.csproj --startup-project DS.WebApi/DS.WebApi.csproj
        // dotnet ef database update      --project DS.Persistence/DS.Persistence.csproj --startup-project DS.WebApi/DS.WebApi.csproj
        // dotnet run --project DS.WebApi/DS.WebApi.csproj seed
        // dotnet publish DS.WebApi/DS.WebApi.csproj

        public static async Task Main(string[] args)
        {
            string fileName = Path.Combine("Logs", "DSWebApi-.log");
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
                .WriteTo.Console()
                .WriteTo.File(fileName, rollingInterval: RollingInterval.Day)
                .CreateLogger();

            var host = CreateHostBuilder(args).Build();

            if (args.Contains("seed"))
            {
                using var scope = host.Services.CreateScope();
                try
                {
                    var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
                    await DbInitializer.RunSeed(configuration, scope.ServiceProvider);
                }
                catch (Exception exception)
                {
                    Log.Fatal(exception, "An error occurred while seeding");
                }
            }
            else
            {
                await host.RunAsync();
            }
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .UseSerilog()
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
