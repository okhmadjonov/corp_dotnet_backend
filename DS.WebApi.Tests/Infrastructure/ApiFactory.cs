using DS.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace DS.WebApi.Tests.Infrastructure
{
    /// <summary>
    /// Haqiqiy PostgreSQL'da test: har ishga tushirishda alohida baza (ds_test_xxxx) yaratiladi,
    /// migratsiya + seed qilinadi, oxirida o'chiriladi. Server va login appsettings.json dagi bilan bir xil
    /// (faqat baza nomi boshqa). Fayllar vaqtinchalik papkaga yoziladi.
    /// </summary>
    public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
        public const string AdminPhone = "998900000000";
        public const string AdminPassword = "Admin12345";

        private readonly string _database = "ds_test_" + Guid.NewGuid().ToString("N")[..8];
        public string StorageRoot { get; } = Path.Combine(Path.GetTempPath(), "ds_test_storage_" + Guid.NewGuid().ToString("N")[..8]);

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, config) =>
            {
                var current = config.Build();
                var connection = new NpgsqlConnectionStringBuilder(current.GetConnectionString("DSDatabase")) { Database = _database };

                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DSDatabase"] = connection.ConnectionString,
                    ["JwtSettings:Issuer"] = "ds-api",
                    ["JwtSettings:Audience"] = "ds-clients",
                    ["JwtSettings:SecretKey"] = "test-secret-key-that-is-long-enough-1234567890",
                    ["JwtSettings:TokenValidityInMinutes"] = "15",
                    ["JwtSettings:RefreshTokenValidityInDays"] = "7",
                    ["SuperAdmin:PhoneNumber"] = AdminPhone,
                    ["SuperAdmin:Password"] = AdminPassword,
                    ["SuperAdmin:FullName"] = "Test Admin",
                    ["Storage:PublicPath"] = Path.Combine(StorageRoot, "static"),
                    ["Storage:PrivatePath"] = Path.Combine(StorageRoot, "private"),
                    ["UseSwagger"] = "true",
                });
            });
        }

        public async Task InitializeAsync()
        {
            using var scope = Services.CreateScope();
            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            await DbInitializer.RunSeed(configuration, scope.ServiceProvider);
        }

        public new async Task DisposeAsync()
        {
            using (var scope = Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<DSDbContext>();
                await db.Database.EnsureDeletedAsync();
            }
            if (Directory.Exists(StorageRoot))
                Directory.Delete(StorageRoot, recursive: true);
            await base.DisposeAsync();
        }

        public T WithDb<T>(Func<DSDbContext, T> action)
        {
            using var scope = Services.CreateScope();
            return action(scope.ServiceProvider.GetRequiredService<DSDbContext>());
        }

        public async Task WithDbAsync(Func<DSDbContext, Task> action)
        {
            using var scope = Services.CreateScope();
            await action(scope.ServiceProvider.GetRequiredService<DSDbContext>());
        }
    }

    [CollectionDefinition(Name)]
    public class ApiCollection : ICollectionFixture<ApiFactory>
    {
        public const string Name = "api";
    }
}
