using System.Net;
using System.Text.Json;
using DS.Domain.Models;
using DS.WebApi.Tests.Infrastructure;
using static DS.WebApi.Tests.Infrastructure.TestClient;

namespace DS.WebApi.Tests
{
    [Collection(ApiCollection.Name)]
    public class CatalogTests
    {
        private readonly ApiFactory _factory;

        public CatalogTests(ApiFactory factory) => _factory = factory;

        private static string[] Slugs(JsonElement items) => items.EnumerateArray().Select(x => x.GetProperty("slug").GetString()!).ToArray();

        [Fact]
        public async Task Catalog_filters_detail_similar_home()
        {
            var admin = await AdminAsync(_factory);
            var refs = await ProductAdminTests.LoadRefsAsync(_factory);
            var tag = Guid.NewGuid().ToString("N")[..6];

            var paid = await ProductAdminTests.CreateProductAsync(admin, refs, "Qishki palto " + tag, price: 120000, enName: $"winter coat {tag}", seasonCount: 1);
            var free = await ProductAdminTests.CreateProductAsync(admin, refs, "Tekin yubka " + tag, price: 0, enName: $"free skirt {tag}", seasonCount: 4);
            var hidden = await ProductAdminTests.CreateProductAsync(admin, refs, "Yashirin " + tag, enName: $"hidden {tag}", isActive: false);
            var paidSlug = paid.GetProperty("slug").GetString()!;
            var freeSlug = free.GetProperty("slug").GetString()!;
            await admin.Http.PostAsync($"/api/v1/admin/products/{paid.GetProperty("id").GetString()}/images", TestFiles.Form(("a.png", TestFiles.Png(), "image/png")));

            var site = new TestClient(_factory);
            var list = await Ok(await site.GetAsync($"/api/v1/products?search={tag}"));
            Assert.Equal(2, list.GetProperty("total").GetInt32());
            Assert.DoesNotContain(hidden.GetProperty("slug").GetString(), Slugs(list.GetProperty("items")));

            var card = list.GetProperty("items").EnumerateArray().First(x => x.GetProperty("slug").GetString() == paidSlug);
            Assert.StartsWith("/static/products/", card.GetProperty("thumbnailUrl").GetString());
            Assert.True(card.GetProperty("isNew").GetBoolean());
            Assert.False(card.GetProperty("isPurchased").GetBoolean());
            var genderKey = card.GetProperty("gender").GetProperty("key").GetString();
            var typeSlug = card.GetProperty("clothingType").GetProperty("slug").GetString();

            Assert.Equal(new[] { freeSlug }, Slugs((await Ok(await site.GetAsync($"/api/v1/products?search={tag}&price=free"))).GetProperty("items")));
            Assert.Equal(new[] { paidSlug, freeSlug }, Slugs((await Ok(await site.GetAsync($"/api/v1/products?search={tag}&sort=expensive"))).GetProperty("items")));
            Assert.Equal(new[] { paidSlug }, Slugs((await Ok(await site.GetAsync($"/api/v1/products?search={tag}&minPrice=1000&maxPrice=200000"))).GetProperty("items")));
            Assert.Equal(new[] { freeSlug }, Slugs((await Ok(await site.GetAsync($"/api/v1/products?search={tag}&season=summer,autumn"))).GetProperty("items")));
            Assert.Equal(2, (await Ok(await site.GetAsync($"/api/v1/products?search={tag}&gender={genderKey}&type={typeSlug}"))).GetProperty("total").GetInt32());
            Assert.Equal(0, (await Ok(await site.GetAsync($"/api/v1/products?search={tag}&gender=nobody"))).GetProperty("total").GetInt32());

            // detail: ko'rishlar soni atomik oshadi
            var detail = await Ok(await site.GetAsync($"/api/v1/products/{paidSlug}"));
            Assert.Equal(1, detail.GetProperty("viewsCount").GetInt32());
            Assert.Equal("Tavsif: Qishki palto " + tag, detail.GetProperty("description").GetString());
            Assert.Single(detail.GetProperty("images").EnumerateArray());
            await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => site.GetAsync($"/api/v1/products/{paidSlug}")));
            detail = await Ok(await site.GetAsync($"/api/v1/products/{paidSlug}"));
            Assert.Equal(7, detail.GetProperty("viewsCount").GetInt32());
            detail = await Ok(await site.GetAsync($"/api/v1/products/{paidSlug}?view=false"));
            Assert.Equal(7, detail.GetProperty("viewsCount").GetInt32());

            await Status(await site.GetAsync($"/api/v1/products/{hidden.GetProperty("slug").GetString()}"), HttpStatusCode.NotFound);
            await Status(await site.GetAsync("/api/v1/products/yoq-narsa"), HttpStatusCode.NotFound);

            var similar = await Ok(await site.GetAsync($"/api/v1/products/{paidSlug}/similar?limit=24"));
            Assert.Contains(freeSlug, Slugs(similar));
            Assert.DoesNotContain(paidSlug, Slugs(similar));

            var home = await Ok(await site.GetAsync("/api/v1/products/home?limit=24"));
            Assert.Contains(freeSlug, Slugs(home.GetProperty("free")));
            Assert.DoesNotContain(paidSlug, Slugs(home.GetProperty("free")));
            Assert.Contains(paidSlug, Slugs(home.GetProperty("newest")));

            // kirgan foydalanuvchi uchun belgilar
            var customer = new TestClient(_factory);
            var userId = Guid.Parse((await customer.RegisterAsync()).GetProperty("user").GetProperty("id").GetString()!);
            var productId = Guid.Parse(paid.GetProperty("id").GetString()!);
            await _factory.WithDbAsync(async db =>
            {
                db.Favorites.Add(new Favorite { UserId = userId, ProductId = productId, CreatedAt = DateTime.UtcNow });
                await db.SaveChangesAsync();
            });
            detail = await Ok(await customer.GetAsync($"/api/v1/products/{paidSlug}"));
            Assert.True(detail.GetProperty("isFavorite").GetBoolean());
            Assert.False(detail.GetProperty("inCart").GetBoolean());
        }

        [Fact]
        public async Task Reserved_slug_is_rejected()
        {
            var admin = await AdminAsync(_factory);
            var refs = await ProductAdminTests.LoadRefsAsync(_factory);
            await Status(await admin.PostAsync("/api/v1/admin/products", new
            {
                slug = "home", name = new { uz = "Uy" }, price = 0, ageCategoryId = refs.AgeCategoryId,
                clothingTypeId = refs.ClothingTypeId, seasonIds = refs.SeasonIds,
            }), HttpStatusCode.Conflict);
        }
    }
}
