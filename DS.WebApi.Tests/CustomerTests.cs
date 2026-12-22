using System.Net;
using System.Text.Json;
using DS.Domain.Enums;
using DS.Domain.Models;
using DS.WebApi.Tests.Infrastructure;
using static DS.WebApi.Tests.Infrastructure.TestClient;

namespace DS.WebApi.Tests
{
    [Collection(ApiCollection.Name)]
    public class CustomerTests
    {
        private readonly ApiFactory _factory;

        public CustomerTests(ApiFactory factory) => _factory = factory;

        private static string Id(JsonElement e) => e.GetProperty("id").GetString()!;

        private static async Task<string> UploadPdfAsync(TestClient admin, JsonElement product, byte[] pdf)
        {
            var files = await Ok(await admin.Http.PostAsync($"/api/v1/admin/products/{Id(product)}/files", TestFiles.Form(("lekalo.pdf", pdf, "application/pdf"))));
            return files[0].GetProperty("id").GetString()!;
        }

        [Fact]
        public async Task Anonymous_gets_401()
        {
            var site = new TestClient(_factory);
            await Status(await site.GetAsync("/api/v1/cart"), HttpStatusCode.Unauthorized);
            await Status(await site.GetAsync("/api/v1/favorites"), HttpStatusCode.Unauthorized);
            await Status(await site.GetAsync($"/api/v1/downloads/{Guid.NewGuid()}"), HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task Favorites_cart_free_checkout_orders_downloads()
        {
            var admin = await AdminAsync(_factory);
            var refs = await ProductAdminTests.LoadRefsAsync(_factory);
            var tag = Guid.NewGuid().ToString("N")[..6];
            var p1 = await ProductAdminTests.CreateProductAsync(admin, refs, "Birinchi " + tag, price: 100000);
            var p2 = await ProductAdminTests.CreateProductAsync(admin, refs, "Ikkinchi " + tag, price: 50000);
            var free = await ProductAdminTests.CreateProductAsync(admin, refs, "Tekin " + tag, price: 0);
            var pdf1 = TestFiles.Pdf();
            var file1 = await UploadPdfAsync(admin, p1, pdf1);
            var freeFile = await UploadPdfAsync(admin, free, TestFiles.Pdf());

            var me = new TestClient(_factory);
            var userId = Guid.Parse((await me.RegisterAsync()).GetProperty("user").GetProperty("id").GetString()!);

            // sevimlilar
            await Status(await me.PostAsync($"/api/v1/favorites/{Id(p1)}"), HttpStatusCode.NoContent);
            await Status(await me.PostAsync($"/api/v1/favorites/{Id(p1)}"), HttpStatusCode.NoContent);
            var favs = await Ok(await me.GetAsync("/api/v1/favorites"));
            Assert.Equal(Id(p1), Id(favs[0]));
            Assert.True(favs[0].GetProperty("isFavorite").GetBoolean());
            await Status(await me.DeleteAsync($"/api/v1/favorites/{Id(p1)}"), HttpStatusCode.NoContent);
            Assert.Equal(0, (await Ok(await me.GetAsync("/api/v1/favorites"))).GetArrayLength());
            await Status(await me.PostAsync($"/api/v1/favorites/{Guid.NewGuid()}"), HttpStatusCode.NotFound);

            // savatcha
            await Status(await me.PostAsync($"/api/v1/cart/{Id(free)}"), HttpStatusCode.BadRequest);
            await Ok(await me.PostAsync($"/api/v1/cart/{Id(p1)}"));
            await Ok(await me.PostAsync($"/api/v1/cart/{Id(p1)}"));
            var cart = await Ok(await me.PostAsync($"/api/v1/cart/{Id(p2)}"));
            Assert.Equal(2, cart.GetProperty("count").GetInt32());
            Assert.Equal(150000m, cart.GetProperty("total").GetDecimal());
            cart = await Ok(await me.DeleteAsync($"/api/v1/cart/{Id(p2)}"));
            Assert.Equal(1, cart.GetProperty("count").GetInt32());
            await Ok(await me.PostAsync($"/api/v1/cart/{Id(p2)}"));

            // xaridsiz yuklab bo'lmaydi
            await Status(await me.GetAsync($"/api/v1/downloads/{file1}"), HttpStatusCode.Forbidden);
            await Status(await me.GetAsync($"/api/v1/downloads/{Guid.NewGuid()}"), HttpStatusCode.NotFound);

            // tekin lekalo
            await Status(await me.PostAsync($"/api/v1/purchases/free/{Id(p1)}"), HttpStatusCode.BadRequest);
            var claimed = await Ok(await me.PostAsync($"/api/v1/purchases/free/{Id(free)}"));
            Assert.Equal("Free", claimed.GetProperty("source").GetString());
            Assert.Equal($"/api/v1/downloads/{freeFile}", claimed.GetProperty("files")[0].GetProperty("downloadUrl").GetString());
            await Ok(await me.PostAsync($"/api/v1/purchases/free/{Id(free)}"));   // takroriy — xato emas
            Assert.Equal(HttpStatusCode.OK, (await me.GetAsync($"/api/v1/downloads/{freeFile}")).StatusCode);

            // checkout
            var order = await Ok(await me.PostAsync("/api/v1/orders/checkout"), HttpStatusCode.Created);
            Assert.Equal("Pending", order.GetProperty("status").GetString());
            Assert.Equal(150000m, order.GetProperty("totalAmount").GetDecimal());
            Assert.Equal(2, order.GetProperty("itemsCount").GetInt32());
            Assert.True(order.GetProperty("number").GetInt64() >= 1001);
            Assert.Equal(0, (await Ok(await me.GetAsync("/api/v1/cart"))).GetProperty("count").GetInt32());
            await Status(await me.PostAsync("/api/v1/orders/checkout"), HttpStatusCode.BadRequest);

            var orders = await Ok(await me.GetAsync("/api/v1/orders"));
            Assert.Equal(1, orders.GetProperty("total").GetInt32());
            await Ok(await me.GetAsync($"/api/v1/orders/{Id(order)}"));

            var stranger = new TestClient(_factory);
            await stranger.RegisterAsync();
            await Status(await stranger.GetAsync($"/api/v1/orders/{Id(order)}"), HttpStatusCode.NotFound);
            await Status(await stranger.PostAsync($"/api/v1/orders/{Id(order)}/cancel"), HttpStatusCode.NotFound);

            var cancelled = await Ok(await me.PostAsync($"/api/v1/orders/{Id(order)}/cancel"));
            Assert.Equal("Cancelled", cancelled.GetProperty("status").GetString());
            await Status(await me.PostAsync($"/api/v1/orders/{Id(order)}/cancel"), HttpStatusCode.Conflict);

            // to'langan deb hisoblaymiz (admin tasdiqlash 7-bosqichda) → yuklab olish ochiladi
            await _factory.WithDbAsync(async db =>
            {
                db.Purchases.Add(new Purchase { UserId = userId, ProductId = Guid.Parse(Id(p1)), Source = PurchaseSource.AdminGrant, CreatedAt = DateTime.UtcNow });
                await db.SaveChangesAsync();
            });
            await Status(await me.PostAsync($"/api/v1/cart/{Id(p1)}"), HttpStatusCode.Conflict);
            var detail = await Ok(await me.GetAsync($"/api/v1/products/{p1.GetProperty("slug").GetString()}"));
            Assert.True(detail.GetProperty("isPurchased").GetBoolean());
            var download = await me.GetAsync($"/api/v1/downloads/{file1}");
            Assert.Equal(HttpStatusCode.OK, download.StatusCode);
            Assert.Equal(pdf1, await download.Content.ReadAsByteArrayAsync());
            Assert.Equal("lekalo.pdf", download.Content.Headers.ContentDisposition?.FileName?.Trim('"'));

            // lekalo o'chirilsa ham xaridor yuklab oladi
            await Status(await admin.DeleteAsync($"/api/v1/admin/products/{Id(p1)}"), HttpStatusCode.NoContent);
            var purchases = await Ok(await me.GetAsync("/api/v1/purchases"));
            Assert.Equal(2, purchases.GetArrayLength());
            var deleted = purchases.EnumerateArray().First(x => x.GetProperty("productId").GetString() == Id(p1));
            Assert.Equal(JsonValueKind.Null, deleted.GetProperty("slug").ValueKind);
            Assert.Equal("Birinchi " + tag, deleted.GetProperty("name").GetString());
            Assert.Equal(HttpStatusCode.OK, (await me.GetAsync($"/api/v1/downloads/{file1}")).StatusCode);
            await Status(await stranger.GetAsync($"/api/v1/downloads/{file1}"), HttpStatusCode.Forbidden);
        }
    }
}
