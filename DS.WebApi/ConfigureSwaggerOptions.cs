using Asp.Versioning.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

namespace DS.WebApi
{
    public class ConfigureSwaggerOptions : IConfigureOptions<SwaggerGenOptions>
    {
        private const string SchemeName = "Bearer";

        private readonly IApiVersionDescriptionProvider _provider;

        public ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider) =>
            _provider = provider;

        public void Configure(SwaggerGenOptions options)
        {
            foreach (var description in _provider.ApiVersionDescriptions)
            {
                var apiVersion = description.ApiVersion.ToString();
                options.SwaggerDoc(description.GroupName,
                    new OpenApiInfo
                    {
                        Version = apiVersion,
                        Title = $"D&S API {apiVersion}",
                        Description = "D&S: kiyim lekalolari do'koni",
                    });
            }

            options.AddSecurityDefinition(SchemeName,
                new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Access token (Bearer prefiksisiz kiriting)"
                });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(SchemeName, document)] = []
            });

            // takrorlanmas id: AdminProducts_List, Products_List ...
            options.CustomOperationIds(apiDescription =>
                apiDescription.TryGetMethodInfo(out MethodInfo methodInfo)
                    ? $"{methodInfo.DeclaringType?.Name.Replace("Controller", string.Empty)}_{methodInfo.Name}"
                    : null);

            // /// izohlar (DS.WebApi va DS.Application XML fayllari)
            foreach (var xml in new[] { "DS.WebApi.xml", "DS.Application.xml" })
            {
                var path = Path.Combine(AppContext.BaseDirectory, xml);
                if (File.Exists(path))
                    options.IncludeXmlComments(path, includeControllerXmlComments: true);
            }
        }
    }
}