using System.Net;
using System.Text.Json;
using DS.WebApi.Tests.Infrastructure;
using static DS.WebApi.Tests.Infrastructure.TestClient;

namespace DS.WebApi.Tests
{
    [Collection(ApiCollection.Name)]
    public class ProductAdminTests
    {
        private readonly ApiFactory _factory;

        public ProductAdminTests(ApiFactory factory) => _factory = factory;

        public record Refs(string AgeCategoryId, string ClothingTypeId, string[] SeasonIds);

        public static async Task<Refs> LoadRefsAsync(ApiFactory factory)
        {
            var client = new TestClient(factory);
            var ages = await Ok(await client.GetAsync("/api/v1/age-categories"));
            var types = await Ok(await client.GetAsync("/api/v1/clothing-types"));
            var seasons = await Ok(await client.GetAsync("/api/v1/seasons"));
            return new Refs(
                ages[0].GetProperty("id").GetString()!,
                types[0].GetProperty("id").GetString()!,
                seasons.EnumerateArray().Select(s => s.GetProperty("id").GetString()!).ToArray());
        }

        /// <summary>Admin sifatida lekalo yaratadi va javobni qaytaradi</summary>
        public static async Task<JsonElement> CreateProductAsync(TestClient admin, Refs refs, string uzName, decimal price = 50000,
            string? enName = null, bool isActive = true, int seasonCount = 2)
        {
            var name = new Dictionary<string, string> { ["uz"] = uzName };
            if (enName != null) name["en"] = enName;
            return await Ok(await admin.PostAsync("/api/v1/admin/products", new
            {
                name,
                description = new Dictionary<string, string> { ["uz"] = "Tavsif: " + uzName },
                price,
                sizeRange = "42–52",
                ageCategoryId = refs.AgeCategoryId,
                clothingTypeId = refs.ClothingTypeId,
                seasonIds = refs.SeasonIds.Take(seasonCount).ToArray(),
                isActive,
            }), HttpStatusCode.Created);
        }

        [Fact]
        public async Task Product_crud_slug_and_filters()
        {
            var admin = await AdminAsync(_factory);
            var refs = await LoadRefsAsync(_factory);
            var tag = Guid.NewGuid().ToString("N")[..6];

            var first = await CreateProductAsync(admin, refs, "Yozgi ko'ylak " + tag, enName: "Summer dress " + tag);
            Assert.Equal($"summer-dress-{tag}", first.GetProperty("slug").GetString());
            Assert.Equal(2, first.GetProperty("seasonIds").GetArrayLength());
            Assert.Equal(new[] { "uz-Cyrl", "ru" }, first.GetProperty("missingLanguages").EnumerateArray().Select(x => x.GetString()).ToArray());

            var second = await CreateProductAsync(admin, refs, "Boshqa " + tag, price: 0, enName: "Summer dress " + tag);
            Assert.Equal($"summer-dress-{tag}-2", second.GetProperty("slug").GetString());
            Assert.True(second.GetProperty("isFree").GetBoolean());

            // qo'lda band slug → 409; validatsiya → 400
            await Status(await admin.PostAsync("/api/v1/admin/products", new
            {
                slug = $"summer-dress-{tag}", name = new { uz = "X" }, price = 1, ageCategoryId = refs.AgeCategoryId,
                clothingTypeId = refs.ClothingTypeId, seasonIds = refs.SeasonIds,
            }), HttpStatusCode.Conflict);
            var bad = await Status(await admin.PostAsync("/api/v1/admin/products", new
            {
                name = new { uz = "X" }, price = -5, ageCategoryId = refs.AgeCategoryId, clothingTypeId = refs.ClothingTypeId, seasonIds = Array.Empty<string>(),
            }), HttpStatusCode.BadRequest);
            Assert.True(bad.GetProperty("errors").TryGetProperty("price", out _));
            Assert.True(bad.GetProperty("errors").TryGetProperty("seasonIds", out _));

            // tahrirlash: fasllar va tarjimalar
            var id = first.GetProperty("id").GetString();
            var updated = await Ok(await admin.PutAsync($"/api/v1/admin/products/{id}", new
            {
                slug = first.GetProperty("slug").GetString(),
                name = new Dictionary<string, string> { ["uz"] = "Yozgi ko'ylak " + tag, ["uz-Cyrl"] = "Ёзги кўйлак", ["ru"] = "Летнее платье", ["en"] = "Summer dress" },
                price = 75000,
                ageCategoryId = refs.AgeCategoryId,
                clothingTypeId = refs.ClothingTypeId,
                seasonIds = refs.SeasonIds.Skip(3).ToArray(),
                isActive = true,
            }));
            Assert.Empty(updated.GetProperty("missingLanguages").EnumerateArray());
            Assert.Equal(refs.SeasonIds[3], updated.GetProperty("seasonIds")[0].GetString());
            Assert.Equal(75000m, updated.GetProperty("price").GetDecimal());
            Assert.Equal("", updated.GetProperty("description").GetProperty("ru").GetString());

            // ro'yxat: qidiruv (ruscha nom bo'yicha ham), filtrlar
            admin.Language("ru");
            var list = await Ok(await admin.GetAsync($"/api/v1/admin/products?search={tag}&sort=cheap"));
            Assert.Equal(2, list.GetProperty("total").GetInt32());
            Assert.Equal(second.GetProperty("id").GetString(), list.GetProperty("items")[0].GetProperty("id").GetString());
            Assert.Equal("Летнее платье", list.GetProperty("items")[1].GetProperty("name").GetString());

            list = await Ok(await admin.GetAsync($"/api/v1/admin/products?search={tag}&price=free"));
            Assert.Equal(1, list.GetProperty("total").GetInt32());
            list = await Ok(await admin.GetAsync($"/api/v1/admin/products?search={tag}&missingLanguage=ru"));
            Assert.Equal(second.GetProperty("id").GetString(), list.GetProperty("items")[0].GetProperty("id").GetString());
            list = await Ok(await admin.GetAsync($"/api/v1/admin/products?search=летнее"));
            Assert.True(list.GetProperty("total").GetInt32() >= 1);

            await Status(await admin.DeleteAsync($"/api/v1/admin/products/{id}"), HttpStatusCode.NoContent);
            await Status(await admin.GetAsync($"/api/v1/admin/products/{id}"), HttpStatusCode.NotFound);

            // o'chirilgan lekaloning slugi yana bo'sh
            var again = await CreateProductAsync(admin, refs, "Qayta " + tag, enName: "Summer dress " + tag);
            Assert.Equal($"summer-dress-{tag}", again.GetProperty("slug").GetString());
        }

        [Fact]
        public async Task Images_upload_main_order_limit_delete()
        {
            var admin = await AdminAsync(_factory);
            var refs = await LoadRefsAsync(_factory);
            var product = await CreateProductAsync(admin, refs, "Rasmli " + Guid.NewGuid().ToString("N")[..6]);
            var url = $"/api/v1/admin/products/{product.GetProperty("id").GetString()}/images";

            var images = await Ok(await admin.Http.PostAsync(url, TestFiles.Form(("a.png", TestFiles.Png(2400, 1200), "image/png"), ("b.png", TestFiles.Png(), "image/png"))));
            Assert.Equal(2, images.GetArrayLength());
            Assert.True(images[0].GetProperty("isMain").GetBoolean());
            var firstId = images[0].GetProperty("id").GetString();
            var secondId = images[1].GetProperty("id").GetString();

            // ochiq URL ishlaydi, WEBP, 1600 px gacha kichraytirilgan
            var file = await admin.Http.GetAsync(images[0].GetProperty("url").GetString());
            Assert.Equal(HttpStatusCode.OK, file.StatusCode);
            Assert.Equal("image/webp", file.Content.Headers.ContentType?.MediaType);
            using (var decoded = SkiaSharp.SKBitmap.Decode(await file.Content.ReadAsByteArrayAsync()))
                Assert.Equal(1600, decoded.Width);
            Assert.Equal(HttpStatusCode.OK, (await admin.Http.GetAsync(images[0].GetProperty("thumbnailUrl").GetString())).StatusCode);

            images = await Ok(await admin.PutAsync($"{url}/{secondId}/main", new { }));
            Assert.Equal(secondId, images[0].GetProperty("id").GetString());

            images = await Ok(await admin.PutAsync($"{url}/order", new { imageIds = new[] { secondId, firstId } }));
            await Status(await admin.PutAsync($"{url}/order", new { imageIds = new[] { firstId } }), HttpStatusCode.BadRequest);

            // rasm emas → 400; limit (4) → 400
            await Status(await admin.Http.PostAsync(url, TestFiles.Form(("x.png", TestFiles.Pdf(), "image/png"))), HttpStatusCode.BadRequest);
            await Status(await admin.Http.PostAsync(url, TestFiles.Form(
                ("c.png", TestFiles.Png(), "image/png"), ("d.png", TestFiles.Png(), "image/png"), ("e.png", TestFiles.Png(), "image/png"))), HttpStatusCode.BadRequest);

            // asosiy rasm o'chsa, keyingisi asosiy bo'ladi; fayl diskdan ham o'chadi
            var mainUrl = images[0].GetProperty("url").GetString();
            images = await Ok(await admin.DeleteAsync($"{url}/{secondId}"));
            Assert.Equal(1, images.GetArrayLength());
            Assert.True(images[0].GetProperty("isMain").GetBoolean());
            Assert.Equal(HttpStatusCode.NotFound, (await admin.Http.GetAsync(mainUrl)).StatusCode);

            var list = await Ok(await admin.GetAsync($"/api/v1/admin/products?search={product.GetProperty("slug").GetString()}"));
            Assert.Equal(images[0].GetProperty("thumbnailUrl").GetString(), list.GetProperty("items")[0].GetProperty("thumbnailUrl").GetString());
        }

        [Fact]
        public async Task Pattern_files_are_private()
        {
            var admin = await AdminAsync(_factory);
            var refs = await LoadRefsAsync(_factory);
            var product = await CreateProductAsync(admin, refs, "Faylli " + Guid.NewGuid().ToString("N")[..6]);
            var url = $"/api/v1/admin/products/{product.GetProperty("id").GetString()}/files";

            var pdf = TestFiles.Pdf();
            var files = await Ok(await admin.Http.PostAsync(url, TestFiles.Form(("..\\..\\Lekalo 42.pdf", pdf, "application/pdf"), ("chizma.png", TestFiles.Png(), "image/png"))));
            Assert.Equal(2, files.GetArrayLength());
            Assert.Equal("Lekalo 42.pdf", files[0].GetProperty("originalName").GetString());
            Assert.Equal("Pdf", files[0].GetProperty("fileType").GetString());
            Assert.Equal("Image", files[1].GetProperty("fileType").GetString());

            await Status(await admin.Http.PostAsync(url, TestFiles.Form(("virus.pdf", TestFiles.Text(), "application/pdf"))), HttpStatusCode.BadRequest);

            var fileId = files[0].GetProperty("id").GetString();
            var download = await admin.Http.GetAsync($"{url}/{fileId}");
            Assert.Equal(HttpStatusCode.OK, download.StatusCode);
            Assert.Equal("application/pdf", download.Content.Headers.ContentType?.MediaType);
            Assert.Equal(pdf, await download.Content.ReadAsByteArrayAsync());

            var customer = new TestClient(_factory);
            await customer.RegisterAsync();
            await Status(await customer.GetAsync($"{url}/{fileId}"), HttpStatusCode.Forbidden);
            await Status(await customer.GetAsync("/api/v1/admin/products"), HttpStatusCode.Forbidden);

            files = await Ok(await admin.DeleteAsync($"{url}/{fileId}"));
            Assert.Equal(1, files.GetArrayLength());
            await Status(await admin.GetAsync($"{url}/{fileId}"), HttpStatusCode.NotFound);
        }
    }
}
