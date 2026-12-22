using DS.Domain.Constants;
using DS.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace DS.Persistence
{
    // dotnet run --project DS.WebApi/DS.WebApi.csproj seed
    // Qayta ishga tushirish xavfsiz: bor yozuvlar takrorlanmaydi.
    public class DbInitializer
    {
        public static async Task RunSeed(IConfiguration configuration, IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<DSDbContext>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<Role>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<User>>();

            await context.Database.MigrateAsync();

            var languages = await SeedLanguages(context);
            await SeedGenders(context, languages);
            await SeedSeasons(context, languages);
            await SeedRoles(roleManager);
            await SeedSuperAdmin(configuration, userManager);

            Log.Information("Seed tugadi");
        }

        private static async Task<Dictionary<string, Language>> SeedLanguages(DSDbContext context)
        {
            var items = new[]
            {
                new Language { Code = "uz", Name = "O'zbekcha", IsDefault = true, SortOrder = 1 },
                new Language { Code = "uz-Cyrl", Name = "Ўзбекча", SortOrder = 2 },
                new Language { Code = "ru", Name = "Русский", SortOrder = 3 },
                new Language { Code = "en", Name = "English", SortOrder = 4 },
            };

            foreach (var item in items)
            {
                if (!await context.Languages.AnyAsync(x => x.Code == item.Code))
                    context.Languages.Add(item);
            }
            await context.SaveChangesAsync();

            return await context.Languages.ToDictionaryAsync(x => x.Code);
        }

        // Nomlar tartibi: uz, uz-Cyrl, ru, en
        private static async Task SeedGenders(DSDbContext context, Dictionary<string, Language> languages)
        {
            var items = new (string Key, int Sort, string[] Names)[]
            {
                ("male", 1, new[] { "Erkaklar", "Эркаклар", "Мужчинам", "Men" }),
                ("female", 2, new[] { "Ayollar", "Аёллар", "Женщинам", "Women" }),
                ("kids", 3, new[] { "Bolalar", "Болалар", "Детям", "Kids" }),
            };

            foreach (var (key, sort, names) in items)
            {
                if (await context.Genders.AnyAsync(x => x.Key == key))
                    continue;

                var gender = new Gender { Key = key, SortOrder = sort };
                AddTranslations(languages, names, (lang, name) =>
                    gender.Translations.Add(new GenderTranslate { Language = lang, Name = name }));
                context.Genders.Add(gender);
            }
            await context.SaveChangesAsync();
        }

        private static async Task SeedSeasons(DSDbContext context, Dictionary<string, Language> languages)
        {
            var items = new (string Key, int Sort, string[] Names)[]
            {
                ("winter", 1, new[] { "Qish", "Қиш", "Зима", "Winter" }),
                ("spring", 2, new[] { "Bahor", "Баҳор", "Весна", "Spring" }),
                ("summer", 3, new[] { "Yoz", "Ёз", "Лето", "Summer" }),
                ("autumn", 4, new[] { "Kuz", "Куз", "Осень", "Autumn" }),
            };

            foreach (var (key, sort, names) in items)
            {
                if (await context.Seasons.AnyAsync(x => x.Key == key))
                    continue;

                var season = new Season { Key = key, SortOrder = sort };
                AddTranslations(languages, names, (lang, name) =>
                    season.Translations.Add(new SeasonTranslate { Language = lang, Name = name }));
                context.Seasons.Add(season);
            }
            await context.SaveChangesAsync();
        }

        private static void AddTranslations(Dictionary<string, Language> languages, string[] names, Action<Language, string> add)
        {
            var codes = new[] { "uz", "uz-Cyrl", "ru", "en" };
            for (var i = 0; i < codes.Length; i++)
                add(languages[codes[i]], names[i]);
        }

        private static async Task SeedRoles(RoleManager<Role> roleManager)
        {
            var items = new[]
            {
                new Role { Name = Roles.SuperAdmin, Description = "Hamma huquqlar" },
                new Role { Name = Roles.Operator, Description = "Katalog va buyurtmalarni boshqarish" },
                new Role { Name = Roles.Customer, Description = "Saytdagi xaridor" },
            };

            foreach (var role in items)
            {
                if (!await roleManager.RoleExistsAsync(role.Name!))
                    EnsureSucceeded(await roleManager.CreateAsync(role), $"Rol: {role.Name}");
            }
        }

        private static async Task SeedSuperAdmin(IConfiguration configuration, UserManager<User> userManager)
        {
            var phone = configuration["SuperAdmin:PhoneNumber"];
            var password = configuration["SuperAdmin:Password"];
            var fullName = configuration["SuperAdmin:FullName"] ?? "Super Admin";

            if (string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException("appsettings.json: SuperAdmin:PhoneNumber va SuperAdmin:Password to'ldirilmagan");

            if (await userManager.FindByNameAsync(phone) != null)
                return;

            var user = new User
            {
                UserName = phone,
                PhoneNumber = phone,
                PhoneNumberConfirmed = true,
                FullName = fullName,
                IsActive = true,
            };

            EnsureSucceeded(await userManager.CreateAsync(user, password), "Super admin");
            EnsureSucceeded(await userManager.AddToRoleAsync(user, Roles.SuperAdmin), "Super admin roli");
        }

        private static void EnsureSucceeded(IdentityResult result, string what)
        {
            if (!result.Succeeded)
                throw new InvalidOperationException($"{what}: " + string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }
}