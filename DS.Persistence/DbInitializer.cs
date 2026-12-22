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
            await SeedAgeCategories(context, languages);
            await SeedClothingTypes(context, languages);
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

        // Faqat jadval butunlay bo'sh bo'lsa (o'chirilganlari ham hisobga olinadi) — admin keyin o'zi tahrirlaydi
        private static async Task SeedAgeCategories(DSDbContext context, Dictionary<string, Language> languages)
        {
            if (await context.AgeCategories.IgnoreQueryFilters().AnyAsync())
                return;

            var genders = await context.Genders.ToDictionaryAsync(x => x.Key, x => x.Id);
            var items = new (string Gender, int? Min, int? Max, string[] Names)[]
            {
                ("female", 144, 216, new[] { "Qizlar (12–17 yosh)", "Қизлар (12–17 ёш)", "Девочки-подростки (12–17 лет)", "Teen girls (12–17)" }),
                ("female", 216, 360, new[] { "Yosh ayollar (18–30)", "Ёш аёллар (18–30)", "Молодые женщины (18–30)", "Young women (18–30)" }),
                ("female", 360, 600, new[] { "Ayollar (30–50)", "Аёллар (30–50)", "Женщины (30–50)", "Women (30–50)" }),
                ("female", 600, null, new[] { "50 yoshdan katta", "50 ёшдан катта", "Старше 50", "50+" }),
                ("male", 144, 216, new[] { "O'smirlar (12–17 yosh)", "Ўсмирлар (12–17 ёш)", "Подростки (12–17 лет)", "Teen boys (12–17)" }),
                ("male", 216, 360, new[] { "Yigitlar (18–30)", "Йигитлар (18–30)", "Молодые мужчины (18–30)", "Young men (18–30)" }),
                ("male", 360, 600, new[] { "Erkaklar (30–50)", "Эркаклар (30–50)", "Мужчины (30–50)", "Men (30–50)" }),
                ("male", 600, null, new[] { "50 yoshdan katta", "50 ёшдан катта", "Старше 50", "50+" }),
                ("kids", 0, 12, new[] { "Chaqaloqlar (0–1 yosh)", "Чақалоқлар (0–1 ёш)", "Малыши (0–1 год)", "Babies (0–1)" }),
                ("kids", 12, 36, new[] { "1–3 yosh", "1–3 ёш", "1–3 года", "1–3 years" }),
                ("kids", 36, 84, new[] { "3–7 yosh", "3–7 ёш", "3–7 лет", "3–7 years" }),
                ("kids", 84, 144, new[] { "7–12 yosh", "7–12 ёш", "7–12 лет", "7–12 years" }),
            };

            var sort = 0;
            foreach (var (gender, min, max, names) in items)
            {
                var item = new AgeCategory { GenderId = genders[gender], MinAgeMonths = min, MaxAgeMonths = max, SortOrder = ++sort, IsActive = true };
                AddTranslations(languages, names, (lang, name) =>
                    item.Translations.Add(new AgeCategoryTranslate { Language = lang, Name = name }));
                context.AgeCategories.Add(item);
            }
            await context.SaveChangesAsync();
        }

        private static async Task SeedClothingTypes(DSDbContext context, Dictionary<string, Language> languages)
        {
            if (await context.ClothingTypes.IgnoreQueryFilters().AnyAsync())
                return;

            var items = new (string Slug, string[] Names)[]
            {
                ("dress", new[] { "Ko'ylak", "Кўйлак", "Платье", "Dress" }),
                ("shirt", new[] { "Erkaklar ko'ylagi", "Эркаклар кўйлаги", "Рубашка", "Shirt" }),
                ("blouse", new[] { "Bluzka", "Блузка", "Блузка", "Blouse" }),
                ("pants", new[] { "Shim", "Шим", "Брюки", "Pants" }),
                ("skirt", new[] { "Yubka", "Юбка", "Юбка", "Skirt" }),
                ("jacket", new[] { "Kurtka", "Куртка", "Куртка", "Jacket" }),
                ("coat", new[] { "Palto", "Пальто", "Пальто", "Coat" }),
                ("suit", new[] { "Kostyum", "Костюм", "Костюм", "Suit" }),
                ("tshirt", new[] { "Futbolka", "Футболка", "Футболка", "T-shirt" }),
                ("sweater", new[] { "Sviter", "Свитер", "Свитер", "Sweater" }),
                ("hoodie", new[] { "Xudi", "Худи", "Худи", "Hoodie" }),
                ("abaya", new[] { "Abaya", "Абая", "Абая", "Abaya" }),
            };

            var sort = 0;
            foreach (var (slug, names) in items)
            {
                var item = new ClothingType { Slug = slug, SortOrder = ++sort, IsActive = true };
                AddTranslations(languages, names, (lang, name) =>
                    item.Translations.Add(new ClothingTypeTranslate { Language = lang, Name = name }));
                context.ClothingTypes.Add(item);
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