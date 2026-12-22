using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.Testing;

namespace DS.WebApi.Tests.Infrastructure
{
    /// <summary>Bitta "brauzer": o'z cookie'lari (refresh token) va access token'i bor</summary>
    public class TestClient
    {
        public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() },
        };

        private static int _phoneSeq = 100000;

        public HttpClient Http { get; }
        public string? AccessToken { get; private set; }

        public TestClient(ApiFactory factory, string app = "site")
        {
            Http = factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = true });
            Http.DefaultRequestHeaders.Add("X-App", app);
        }

        public static string NewPhone() => "99891" + Interlocked.Increment(ref _phoneSeq).ToString("D7");

        public void UseToken(string? token)
        {
            AccessToken = token;
            Http.DefaultRequestHeaders.Authorization = token == null ? null : new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<JsonElement> RegisterAsync(string? phone = null, string password = "Parol12345", string fullName = "Test Xaridor")
        {
            var res = await Http.PostAsJsonAsync("/api/v1/auth/register", new { phoneNumber = phone ?? NewPhone(), password, fullName });
            var body = await Ok(res);
            UseToken(body.GetProperty("accessToken").GetString());
            return body;
        }

        public async Task<JsonElement> LoginAsync(string phone, string password)
        {
            var res = await Http.PostAsJsonAsync("/api/v1/auth/login", new { phoneNumber = phone, password });
            var body = await Ok(res);
            UseToken(body.GetProperty("accessToken").GetString());
            return body;
        }

        /// <summary>Seed qilingan super admin sifatida kirgan admin panel klienti</summary>
        public static async Task<TestClient> AdminAsync(ApiFactory factory)
        {
            var client = new TestClient(factory, "admin");
            await client.LoginAsync(ApiFactory.AdminPhone, ApiFactory.AdminPassword);
            return client;
        }

        public void Language(string code)
        {
            Http.DefaultRequestHeaders.AcceptLanguage.Clear();
            Http.DefaultRequestHeaders.AcceptLanguage.ParseAdd(code);
        }

        public Task<HttpResponseMessage> GetAsync(string url) => Http.GetAsync(url);
        public Task<HttpResponseMessage> PostAsync(string url, object? body = null) => Http.PostAsJsonAsync(url, body ?? new { }, Json);
        public Task<HttpResponseMessage> PutAsync(string url, object body) => Http.PutAsJsonAsync(url, body, Json);
        public Task<HttpResponseMessage> DeleteAsync(string url) => Http.DeleteAsync(url);

        public static async Task<JsonElement> Ok(HttpResponseMessage res, HttpStatusCode expected = HttpStatusCode.OK)
        {
            var text = await res.Content.ReadAsStringAsync();
            Assert.True(res.StatusCode == expected, $"Kutilgan {(int)expected}, keldi {(int)res.StatusCode}: {text}");
            return string.IsNullOrEmpty(text) ? default : JsonDocument.Parse(text).RootElement.Clone();
        }

        public static async Task<JsonElement> Status(HttpResponseMessage res, HttpStatusCode expected) => await Ok(res, expected);
    }
}
