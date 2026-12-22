using System.Net;
using System.Text.Json;
using DS.WebApi.Tests.Infrastructure;
using static DS.WebApi.Tests.Infrastructure.TestClient;

namespace DS.WebApi.Tests
{
    [Collection(ApiCollection.Name)]
    public class LookupTests
    {
        private readonly ApiFactory _factory;

        public LookupTests(ApiFactory factory) => _factory = factory;

        private static Dictionary<string, string> Names(string uz, string? ru = null) =>
            ru == null ? new() { ["uz"] = uz } : new() { ["uz"] = uz, ["ru"] = ru };

        private async Task<string> GenderId(string key)
        {
            var genders = await Ok(await new TestClient(_factory).GetAsync("/api/v1/genders"));
            return genders.EnumerateArray().First(g => g.GetProperty("key").GetString() == key).GetProperty("id").GetString()!;
        }

        [Fact]
        public async Task Public_lookups_are_localized()
        {
            var client = new TestClient(_factory);
            var langs = await Ok(await client.GetAsync("/api/v1/languages"));
            Assert.Equal(4, langs.GetArrayLength());

            client.Language("ru");
            var seasons = await Ok(await client.GetAsync("/api/v1/seasons"));
            Assert.Contains(seasons.EnumerateArray(), s => s.GetProperty("name").GetString() == "Зима");

            var genders = await Ok(await client.GetAsync("/api/v1/genders"));
            var kids = genders.EnumerateArray().First(g => g.GetProperty("key").GetString() == "kids");
            Assert.Equal("Детям", kids.GetProperty("name").GetString());
            Assert.True(kids.GetProperty("ageCategories").GetArrayLength() >= 4);   // default seed

            var types = await Ok(await client.GetAsync("/api/v1/clothing-types"));
            Assert.Contains(types.EnumerateArray(), t => t.GetProperty("slug").GetString() == "dress");
        }

        [Fact]
        public async Task Admin_lookups_require_admin()
        {
            await Status(await new TestClient(_factory).GetAsync("/api/v1/admin/age-categories"), HttpStatusCode.Unauthorized);

            var customer = new TestClient(_factory);
            await customer.RegisterAsync();
            await Status(await customer.GetAsync("/api/v1/admin/clothing-types"), HttpStatusCode.Forbidden);

            var admin = await AdminAsync(_factory);
            var genders = await Ok(await admin.GetAsync("/api/v1/admin/genders"));
            Assert.Equal("Women", genders.EnumerateArray().First(g => g.GetProperty("key").GetString() == "female")
                .GetProperty("name").GetProperty("en").GetString());
            await Ok(await admin.GetAsync("/api/v1/admin/seasons"));
        }

        [Fact]
        public async Task Age_category_crud_and_fallback()
        {
            var admin = await AdminAsync(_factory);
            var female = await GenderId("female");

            var bad = await Status(await admin.PostAsync("/api/v1/admin/age-categories",
                new { genderId = female, name = Names("X"), minAgeMonths = 100, maxAgeMonths = 50 }), HttpStatusCode.BadRequest);
            Assert.True(bad.GetProperty("errors").TryGetProperty("maxAgeMonths", out _));

            await Status(await admin.PostAsync("/api/v1/admin/age-categories",
                new { genderId = female, name = new Dictionary<string, string> { ["ru"] = "Только ру" } }), HttpStatusCode.BadRequest);

            var created = await Ok(await admin.PostAsync("/api/v1/admin/age-categories",
                new { genderId = female, name = Names("Test toifa", "Тест"), minAgeMonths = 24, maxAgeMonths = 48, sortOrder = 99 }), HttpStatusCode.Created);
            var id = created.GetProperty("id").GetString();
            Assert.Equal("Тест", created.GetProperty("name").GetProperty("ru").GetString());
            Assert.Equal(0, created.GetProperty("productsCount").GetInt32());

            // en tarjima yo'q → o'zbekchasi qaytadi
            var site = new TestClient(_factory);
            site.Language("en");
            var list = await Ok(await site.GetAsync($"/api/v1/age-categories?genderId={female}"));
            Assert.Contains(list.EnumerateArray(), a => a.GetProperty("name").GetString() == "Test toifa");

            // nofaol qilinsa saytdan yo'qoladi, adminda qoladi
            var updated = await Ok(await admin.PutAsync($"/api/v1/admin/age-categories/{id}",
                new { genderId = female, name = Names("Test toifa 2"), minAgeMonths = 24, maxAgeMonths = 48, isActive = false }));
            Assert.Equal("", updated.GetProperty("name").GetProperty("ru").GetString());   // bo'sh qilingan tarjima o'chadi
            list = await Ok(await site.GetAsync($"/api/v1/age-categories?genderId={female}"));
            Assert.DoesNotContain(list.EnumerateArray(), a => a.GetProperty("id").GetString() == id);
            await Ok(await admin.GetAsync($"/api/v1/admin/age-categories/{id}"));

            await Status(await admin.DeleteAsync($"/api/v1/admin/age-categories/{id}"), HttpStatusCode.NoContent);
            await Status(await admin.GetAsync($"/api/v1/admin/age-categories/{id}"), HttpStatusCode.NotFound);
        }

        [Fact]
        public async Task Clothing_type_slug_is_generated_and_unique()
        {
            var admin = await AdminAsync(_factory);
            var suffix = Guid.NewGuid().ToString("N")[..6];

            var created = await Ok(await admin.PostAsync("/api/v1/admin/clothing-types",
                new { name = new Dictionary<string, string> { ["uz"] = "Kombinezon " + suffix, ["en"] = "Jumpsuit " + suffix } }), HttpStatusCode.Created);
            Assert.Equal("jumpsuit-" + suffix, created.GetProperty("slug").GetString());

            await Status(await admin.PostAsync("/api/v1/admin/clothing-types",
                new { slug = "jumpsuit-" + suffix, name = Names("Boshqa") }), HttpStatusCode.Conflict);
            await Status(await admin.PostAsync("/api/v1/admin/clothing-types",
                new { slug = "Yomon Slug!", name = Names("Boshqa") }), HttpStatusCode.BadRequest);

            var id = created.GetProperty("id").GetString();
            await Status(await admin.DeleteAsync($"/api/v1/admin/clothing-types/{id}"), HttpStatusCode.NoContent);
        }
    }
}
