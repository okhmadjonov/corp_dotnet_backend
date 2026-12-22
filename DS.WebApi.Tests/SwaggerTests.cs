using DS.WebApi.Tests.Infrastructure;
using static DS.WebApi.Tests.Infrastructure.TestClient;

namespace DS.WebApi.Tests
{
    [Collection(ApiCollection.Name)]
    public class SwaggerTests
    {
        private readonly ApiFactory _factory;

        public SwaggerTests(ApiFactory factory) => _factory = factory;

        [Fact]
        public async Task Swagger_document_is_generated()
        {
            var doc = await Ok(await new TestClient(_factory).GetAsync("/swagger/v1/swagger.json"));
            var paths = doc.GetProperty("paths");
            Assert.True(paths.TryGetProperty("/api/v1/auth/login", out _));
            Assert.True(paths.TryGetProperty("/api/v1/admin/products/{id}/images", out _));
        }
    }
}
