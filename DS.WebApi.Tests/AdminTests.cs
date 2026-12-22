using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using DS.WebApi.Tests.Infrastructure;
using static DS.WebApi.Tests.Infrastructure.TestClient;

namespace DS.WebApi.Tests
{
    [Collection(ApiCollection.Name)]
    public class AdminTests
    {
        private readonly ApiFactory _factory;

        public AdminTests(ApiFactory factory) => _factory = factory;

        private static string Id(JsonElement e) => e.GetProperty("id").GetString()!;

        [Fact]
        public async Task Admin_endpoint_requires_token_and_role()
        {
            await Status(await new TestClient(_factory, "admin").GetAsync("/api/v1/admin/dashboard"), HttpStatusCode.Unauthorized);

            var phone = NewPhone();
            var customer = new TestClient(_factory);
            await customer.RegisterAsync(phone);
            await Status(await customer.GetAsync("/api/v1/admin/dashboard"), HttpStatusCode.Forbidden);

            // xaridor admin panelga kira olmaydi
            var res = await new TestClient(_factory, "admin").Http.PostAsJsonAsync("/api/v1/auth/login", new { phoneNumber = phone, password = "Parol12345" });
            await Status(res, HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Operator_can_read_users_but_not_change_them()
        {
            var admin = await AdminAsync(_factory);
            var phone = NewPhone();
            var created = await Ok(await admin.PostAsync("/api/v1/admin/users",
                new { phoneNumber = phone, fullName = "Operator Test", password = "Operator123", role = "Operator" }), HttpStatusCode.Created);
            Assert.Equal("Operator", created.GetProperty("role").GetString());
            await Status(await admin.PostAsync("/api/v1/admin/users",
                new { phoneNumber = phone, fullName = "X", password = "Operator123", role = "Operator" }), HttpStatusCode.Conflict);

            var op = new TestClient(_factory, "admin");
            await op.LoginAsync(phone, "Operator123");
            await Ok(await op.GetAsync("/api/v1/admin/users?role=Operator"));
            await Ok(await op.GetAsync("/api/v1/admin/dashboard"));
            await Status(await op.PostAsync("/api/v1/admin/users",
                new { phoneNumber = NewPhone(), fullName = "X", password = "Operator123", role = "SuperAdmin" }), HttpStatusCode.Forbidden);
            await Status(await op.PutAsync($"/api/v1/admin/users/{Id(created)}", new { fullName = "X", role = "SuperAdmin", isActive = true }), HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Block_user_and_self_protection_and_reset_password()
        {
            var admin = await AdminAsync(_factory);
            var me = await Ok(await admin.GetAsync("/api/v1/auth/me"));
            await Status(await admin.PutAsync($"/api/v1/admin/users/{Id(me)}", new { fullName = "Test Admin", role = "SuperAdmin", isActive = false }), HttpStatusCode.Forbidden);
            await Status(await admin.PutAsync($"/api/v1/admin/users/{Id(me)}", new { fullName = "Test Admin", role = "Operator", isActive = true }), HttpStatusCode.Forbidden);

            var phone = NewPhone();
            var customer = new TestClient(_factory);
            var userId = (await customer.RegisterAsync(phone)).GetProperty("user").GetProperty("id").GetString();

            var list = await Ok(await admin.GetAsync($"/api/v1/admin/users?search={phone}"));
            Assert.Equal(1, list.GetProperty("total").GetInt32());
            Assert.Equal("Customer", list.GetProperty("items")[0].GetProperty("role").GetString());
            Assert.NotEqual(JsonValueKind.Null, list.GetProperty("items")[0].GetProperty("lastLoginAt").ValueKind);

            var blocked = await Ok(await admin.PutAsync($"/api/v1/admin/users/{userId}", new { fullName = "Bloklangan", role = "Customer", isActive = false }));
            Assert.False(blocked.GetProperty("isActive").GetBoolean());
            await Status(await customer.PostAsync("/api/v1/auth/refresh"), HttpStatusCode.Unauthorized);
            await Status(await new TestClient(_factory).Http.PostAsJsonAsync("/api/v1/auth/login", new { phoneNumber = phone, password = "Parol12345" }), HttpStatusCode.Forbidden);

            await Ok(await admin.PutAsync($"/api/v1/admin/users/{userId}", new { fullName = "Qaytdi", role = "Customer", isActive = true }));
            await Status(await admin.PostAsync($"/api/v1/admin/users/{userId}/reset-password", new { newPassword = "Yangi12345" }), HttpStatusCode.NoContent);
            await new TestClient(_factory).LoginAsync(phone, "Yangi12345");
        }

        [Fact]
        public async Task Orders_mark_paid_grants_and_dashboard()
        {
            var admin = await AdminAsync(_factory);
            var refs = await ProductAdminTests.LoadRefsAsync(_factory);
            var tag = Guid.NewGuid().ToString("N")[..6];
            var p1 = await ProductAdminTests.CreateProductAsync(admin, refs, "Buyurtma 1 " + tag, price: 30000);
            var p2 = await ProductAdminTests.CreateProductAsync(admin, refs, "Buyurtma 2 " + tag, price: 20000);
            var p3 = await ProductAdminTests.CreateProductAsync(admin, refs, "Sovg'a " + tag, price: 99000);

            var customer = new TestClient(_factory);
            var userId = (await customer.RegisterAsync()).GetProperty("user").GetProperty("id").GetString();
            await Ok(await customer.PostAsync($"/api/v1/cart/{Id(p1)}"));
            await Ok(await customer.PostAsync($"/api/v1/cart/{Id(p2)}"));
            var order = await Ok(await customer.PostAsync("/api/v1/orders/checkout"), HttpStatusCode.Created);
            var number = order.GetProperty("number").GetInt64();

            var found = await Ok(await admin.GetAsync($"/api/v1/admin/orders?search={number}"));
            Assert.Equal(1, found.GetProperty("total").GetInt32());
            Assert.Equal(userId, found.GetProperty("items")[0].GetProperty("user").GetProperty("id").GetString());
            Assert.True((await Ok(await admin.GetAsync("/api/v1/admin/orders/counts"))).GetProperty("pending").GetInt32() >= 1);
            Assert.Equal(1, (await Ok(await admin.GetAsync($"/api/v1/admin/orders?status=Pending&userId={userId}"))).GetProperty("total").GetInt32());

            var paid = await Ok(await admin.PostAsync($"/api/v1/admin/orders/{Id(order)}/mark-paid"));
            Assert.Equal("Paid", paid.GetProperty("status").GetString());
            Assert.Equal("Test Admin", paid.GetProperty("confirmedBy").GetProperty("fullName").GetString());
            await Status(await admin.PostAsync($"/api/v1/admin/orders/{Id(order)}/mark-paid"), HttpStatusCode.Conflict);
            await Status(await admin.PostAsync($"/api/v1/admin/orders/{Id(order)}/cancel"), HttpStatusCode.Conflict);

            var mine = await Ok(await customer.GetAsync("/api/v1/purchases"));
            Assert.Equal(2, mine.GetArrayLength());
            Assert.All(mine.EnumerateArray(), x => Assert.Equal("Order", x.GetProperty("source").GetString()));
            Assert.Equal("Paid", (await Ok(await customer.GetAsync($"/api/v1/orders/{Id(order)}"))).GetProperty("status").GetString());

            // qo'lda ruxsat
            var grant = await Ok(await admin.PostAsync("/api/v1/admin/purchases", new { userId, productId = Id(p3) }), HttpStatusCode.Created);
            Assert.Equal("AdminGrant", grant.GetProperty("source").GetString());
            Assert.Equal("Test Admin", grant.GetProperty("grantedBy").GetProperty("fullName").GetString());
            await Status(await admin.PostAsync("/api/v1/admin/purchases", new { userId, productId = Id(p3) }), HttpStatusCode.Conflict);

            var purchases = await Ok(await admin.GetAsync($"/api/v1/admin/purchases?userId={userId}"));
            Assert.Equal(3, purchases.GetProperty("total").GetInt32());
            Assert.Equal(1, (await Ok(await admin.GetAsync($"/api/v1/admin/purchases?userId={userId}&search=sovg"))).GetProperty("total").GetInt32());
            var orderPurchase = purchases.GetProperty("items").EnumerateArray().First(x => x.GetProperty("source").GetString() == "Order");
            Assert.Equal(number, orderPurchase.GetProperty("orderNumber").GetInt64());
            await Status(await admin.DeleteAsync($"/api/v1/admin/purchases/{Id(orderPurchase)}"), HttpStatusCode.Conflict);
            await Status(await admin.DeleteAsync($"/api/v1/admin/purchases/{Id(grant)}"), HttpStatusCode.NoContent);
            Assert.Equal(2, (await Ok(await customer.GetAsync("/api/v1/purchases"))).GetArrayLength());

            // admin bekor qilishi
            await Ok(await customer.PostAsync($"/api/v1/cart/{Id(p3)}"));
            var second = await Ok(await customer.PostAsync("/api/v1/orders/checkout"), HttpStatusCode.Created);
            Assert.Equal("Cancelled", (await Ok(await admin.PostAsync($"/api/v1/admin/orders/{Id(second)}/cancel"))).GetProperty("status").GetString());

            var dashboard = await Ok(await admin.GetAsync("/api/v1/admin/dashboard"));
            Assert.Equal(30, dashboard.GetProperty("salesByDay").GetArrayLength());
            Assert.True(dashboard.GetProperty("orders").GetProperty("revenueTotal").GetDecimal() >= 50000);
            Assert.True(dashboard.GetProperty("salesByDay")[29].GetProperty("revenue").GetDecimal() >= 50000);
            Assert.NotEmpty(dashboard.GetProperty("topProducts").EnumerateArray());
            Assert.NotEmpty(dashboard.GetProperty("recentOrders").EnumerateArray());
        }
    }
}
