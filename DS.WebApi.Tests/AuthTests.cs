using System.Net;
using System.Net.Http.Json;
using DS.WebApi.Tests.Infrastructure;
using static DS.WebApi.Tests.Infrastructure.TestClient;

namespace DS.WebApi.Tests
{
    [Collection(ApiCollection.Name)]
    public class AuthTests
    {
        private readonly ApiFactory _factory;

        public AuthTests(ApiFactory factory) => _factory = factory;

        [Fact]
        public async Task Register_then_me_returns_customer()
        {
            var client = new TestClient(_factory);
            var phone = NewPhone();
            var reg = await client.RegisterAsync(phone, fullName: "Ali Valiyev");
            Assert.Equal("Customer", reg.GetProperty("user").GetProperty("role").GetString());
            Assert.False(reg.TryGetProperty("refreshToken", out _));   // refresh token JSON'da bo'lmasin

            var me = await Ok(await client.GetAsync("/api/v1/auth/me"));
            Assert.Equal(phone, me.GetProperty("phoneNumber").GetString());
            Assert.Equal("Ali Valiyev", me.GetProperty("fullName").GetString());
        }

        [Fact]
        public async Task Refresh_cookie_is_secure_behind_https_proxy()
        {
            // nginx X-Forwarded-Proto: https yuboradi -> cookie Secure bo'lishi kerak
            var phone = NewPhone();
            var behindProxy = new TestClient(_factory);
            behindProxy.Http.DefaultRequestHeaders.Add("X-Forwarded-Proto", "https");
            var res = await behindProxy.Http.PostAsJsonAsync("/api/v1/auth/register", new { phoneNumber = phone, password = "Parol12345", fullName = "Proksi" });
            await Ok(res);
            var cookie = Assert.Single(res.Headers.GetValues("Set-Cookie"));
            Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);

            // oddiy http (lokal ishlab chiqish) -> Secure emas, aks holda localhost'da cookie ishlamaydi
            var plain = await new TestClient(_factory).Http.PostAsJsonAsync("/api/v1/auth/login", new { phoneNumber = phone, password = "Parol12345" });
            await Ok(plain);
            Assert.DoesNotContain("secure", Assert.Single(plain.Headers.GetValues("Set-Cookie")), StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task Register_duplicate_phone_is_409()
        {
            var phone = NewPhone();
            await new TestClient(_factory).RegisterAsync(phone);
            var res = await new TestClient(_factory).Http.PostAsJsonAsync("/api/v1/auth/register",
                new { phoneNumber = "+" + phone, password = "Parol12345", fullName = "X" });
            await Status(res, HttpStatusCode.Conflict);
        }

        [Fact]
        public async Task Validation_errors_have_field_names()
        {
            var res = await new TestClient(_factory).Http.PostAsJsonAsync("/api/v1/auth/register", new { phoneNumber = "123", password = "abc", fullName = "" });
            var body = await Status(res, HttpStatusCode.BadRequest);
            var errors = body.GetProperty("errors");
            Assert.True(errors.TryGetProperty("phoneNumber", out _));
            Assert.True(errors.TryGetProperty("password", out _));
            Assert.True(errors.TryGetProperty("fullName", out _));
        }

        [Fact]
        public async Task Refresh_rotates_cookie_and_logout_ends_session()
        {
            var client = new TestClient(_factory);
            await client.RegisterAsync();

            var first = await Ok(await client.PostAsync("/api/v1/auth/refresh"));
            Assert.False(string.IsNullOrEmpty(first.GetProperty("accessToken").GetString()));
            var second = await Ok(await client.PostAsync("/api/v1/auth/refresh"));
            Assert.NotEqual(first.GetProperty("accessToken").GetString(), second.GetProperty("accessToken").GetString());

            await Status(await client.PostAsync("/api/v1/auth/logout"), HttpStatusCode.NoContent);
            await Status(await client.PostAsync("/api/v1/auth/refresh"), HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task Customer_cannot_login_to_admin_app()
        {
            var phone = NewPhone();
            await new TestClient(_factory).RegisterAsync(phone);
            var admin = new TestClient(_factory, app: "admin");
            var res = await admin.Http.PostAsJsonAsync("/api/v1/auth/login", new { phoneNumber = phone, password = "Parol12345" });
            await Status(res, HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task Super_admin_logs_into_admin_app_with_separate_session()
        {
            var admin = new TestClient(_factory, app: "admin");
            var body = await admin.LoginAsync(ApiFactory.AdminPhone, ApiFactory.AdminPassword);
            Assert.Equal("SuperAdmin", body.GetProperty("user").GetProperty("role").GetString());

            // admin sessiyasi sayt refresh'ida ishlamaydi (cookie nomi boshqa)
            admin.Http.DefaultRequestHeaders.Remove("X-App");
            admin.Http.DefaultRequestHeaders.Add("X-App", "site");
            await Status(await admin.PostAsync("/api/v1/auth/refresh"), HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task Wrong_password_five_times_locks_account()
        {
            var phone = NewPhone();
            await new TestClient(_factory).RegisterAsync(phone);
            var client = new TestClient(_factory);
            for (var i = 0; i < 5; i++)
                await Status(await client.Http.PostAsJsonAsync("/api/v1/auth/login", new { phoneNumber = phone, password = "Notogri123" }), HttpStatusCode.Unauthorized);

            var locked = await Status(await client.Http.PostAsJsonAsync("/api/v1/auth/login", new { phoneNumber = phone, password = "Parol12345" }), HttpStatusCode.Unauthorized);
            Assert.Contains("15 daqiqa", locked.GetProperty("error").GetString());
        }

        [Fact]
        public async Task Change_password_keeps_current_session_and_new_password_works()
        {
            var phone = NewPhone();
            var client = new TestClient(_factory);
            await client.RegisterAsync(phone);

            await Status(await client.PostAsync("/api/v1/auth/change-password", new { currentPassword = "Parol12345", newPassword = "Yangi12345" }), HttpStatusCode.NoContent);
            await Ok(await client.PostAsync("/api/v1/auth/refresh"));   // joriy sessiya tirik

            await new TestClient(_factory).LoginAsync(phone, "Yangi12345");
        }
    }
}
