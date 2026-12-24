using DS.WebApi.Services.Files;
using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using DS.Application;
using DS.Application.Common.Settings;
using DS.Application.Interfaces;
using DS.Domain.Constants;
using DS.Domain.Models;
using DS.Persistence;
using DS.WebApi.Middleware;
using DS.WebApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;

namespace DS.WebApi
{
    public class Startup
    {
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration) => Configuration = configuration;

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddApplication();
            services.AddPersistence(Configuration);

            services.AddIdentityCore<User>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = false;
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
                .AddRoles<Role>()
                .AddEntityFrameworkStores<DSDbContext>();

            // ---------- JWT ----------
            var jwtSection = Configuration.GetSection(JwtSettings.Section);
            services.Configure<JwtSettings>(jwtSection);
            var jwt = jwtSection.Get<JwtSettings>() ?? new JwtSettings();
            if (Encoding.UTF8.GetByteCount(jwt.SecretKey) < 32)
                throw new InvalidOperationException("JwtSettings:SecretKey kamida 32 bayt bo'lsin (appsettings.json)");

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwt.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwt.Audience,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey)),
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromSeconds(30),
                        NameClaimType = ClaimTypes.Name,
                        RoleClaimType = ClaimTypes.Role,
                    };
                    // 401/403 javoblari ham yagona JSON formatda
                    options.Events = new JwtBearerEvents
                    {
                        OnChallenge = async context =>
                        {
                            context.HandleResponse();
                            if (!context.Response.HasStarted)
                                await ErrorResponse.WriteAsync(context.HttpContext, StatusCodes.Status401Unauthorized, "Avval tizimga kiring");
                        },
                        OnForbidden = context =>
                            ErrorResponse.WriteAsync(context.HttpContext, StatusCodes.Status403Forbidden, "Bu amal uchun huquqingiz yo'q"),
                    };
                });

            services.AddAuthorization(options =>
            {
                options.AddPolicy(Policies.Admin, p => p.RequireRole(Roles.AdminRoles));
                options.AddPolicy(Policies.SuperAdmin, p => p.RequireRole(Roles.SuperAdmin));
            });

            // ---------- MVC ----------
            services.AddRouting(o => o.LowercaseUrls = true);
            services.AddControllers()
                .AddJsonOptions(o =>
                {
                    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                    o.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
                })
                .ConfigureApiBehaviorOptions(o =>
                {
                    // noto'g'ri JSON, Guid va h.k. — ham yagona formatda
                    o.InvalidModelStateResponseFactory = context =>
                    {
                        var errors = context.ModelState
                            .Where(x => x.Value?.Errors.Count > 0)
                            .ToDictionary(
                                x => ErrorResponse.CamelCase(x.Key.TrimStart('$', '.')),
                                x => x.Value!.Errors.Select(e => string.IsNullOrEmpty(e.ErrorMessage) ? "Qiymat noto'g'ri" : e.ErrorMessage).ToArray());
                        return new BadRequestObjectResult(new { status = 400, error = "So'rov ma'lumotlari noto'g'ri", errors });
                    };
                });

            var origins = Configuration.GetSection("Cors:Origins").Get<string[]>() ?? Array.Empty<string>();
            services.AddCors(options =>
            {
                options.AddPolicy("Frontends", policy => policy
                    .WithOrigins(origins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials()             // refresh cookie uchun
                    .WithExposedHeaders("Content-Disposition"));
            });

            services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1.0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            })
                .AddMvc()
                .AddApiExplorer(options =>
                {
                    options.GroupNameFormat = "'v'VVV";
                    options.SubstituteApiVersionInUrl = true;
                });

            services.AddTransient<IConfigureOptions<SwaggerGenOptions>, ConfigureSwaggerOptions>();
            services.AddSwaggerGen();

            services.AddHttpContextAccessor();
            services.AddSingleton<ICurrentUserService, CurrentUserService>();
            services.AddSingleton<ICurrentLanguage, CurrentLanguage>();
            services.AddSingleton<RefreshCookie>();
            services.AddSingleton<StorageOptions>();
            services.AddSingleton<IFileStorage, LocalFileStorage>();
            services.AddSingleton<IImageProcessor, SkiaImageProcessor>();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IApiVersionDescriptionProvider provider)
        {
            // nginx orqasida: X-Forwarded-Proto/For dan haqiqiy sxema (https) va IP.
            // Faqat lokal proksidan (127.0.0.1, ::1 — standart KnownProxies) ishoniladi.
            // Shunda refresh cookie serverda Secure bo'ladi (request.IsHttps = true).
            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto,
            });
            app.UseCustomExceptionHandler();

            if (bool.TryParse(Configuration["UseSwagger"], out var useSwagger) && useSwagger)
            {
                app.UseSwagger();
                app.UseSwaggerUI(config =>
                {
                    foreach (var description in provider.ApiVersionDescriptions)
                    {
                        config.SwaggerEndpoint(
                            $"/swagger/{description.GroupName}/swagger.json",
                            description.GroupName.ToUpperInvariant());
                    }
                });
            }

            // ochiq fayllar (mahsulot rasmlari). Lekalo fayllari bu yerda EMAS — private papkada.
            var staticFilesPath = app.ApplicationServices.GetRequiredService<StorageOptions>().PublicPath;
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(staticFilesPath),
                RequestPath = "/static",
                OnPrepareResponse = ctx => ctx.Context.Response.Headers.CacheControl = "public,max-age=604800",
            });

            app.UseRouting();
            app.UseCors("Frontends");
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapGet("/health", () => Results.Ok(new { status = "ok" }));
                endpoints.MapControllers();
            });
        }
    }
}
