using System.Text;
using Catalog.Application.Auth;
using Catalog.Application.Common;
using Catalog.Application.Email;
using Catalog.Application.Imports;
using Catalog.Domain.Boardgames;
using Catalog.Domain.Scrum;
using Catalog.Infrastructure.Email;
using Catalog.Infrastructure.Identity;
using Catalog.Infrastructure.Imports;
using Catalog.Infrastructure.Persistence;
using Catalog.Infrastructure.Persistence.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Catalog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ── EF Core ────────────────────────────────────────────────
        var connection = configuration.GetConnectionString("Default")
                         ?? "Data Source=catalog.db";

        services.AddDbContext<CatalogDbContext>(options => options.UseSqlite(connection));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<CatalogDbContext>());
        services.AddScoped<IReadOnlyDbContext>(sp => sp.GetRequiredService<CatalogDbContext>());

        // ── Repositories ───────────────────────────────────────────
        services.AddScoped<IBoardgameRepository, BoardgameRepository>();
        services.AddScoped<IProjectRepositoryStore, ProjectRepositoryStore>();
        services.AddScoped<IBacklogRepository, BacklogRepository>();
        services.AddScoped<IBoardRepository, BoardRepository>();
        services.AddScoped<IWorkItemRepository, WorkItemRepository>();
        services.AddScoped<ISprintRepository, SprintRepository>();
        services.AddScoped<IUserLookupService, UserLookupService>();

        // ── Identity ───────────────────────────────────────────────
        services
            .AddIdentity<AppUser, AppRole>(opt =>
            {
                opt.Password.RequiredLength = 8;
                opt.Password.RequireNonAlphanumeric = true;
                opt.Password.RequireDigit = true;
                opt.Password.RequireUppercase = true;
                opt.Password.RequireLowercase = true;

                opt.User.RequireUniqueEmail = true;

                opt.Lockout.MaxFailedAccessAttempts = 5;
                opt.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddEntityFrameworkStores<CatalogDbContext>()
            .AddDefaultTokenProviders();

        // ── JWT ────────────────────────────────────────────────────
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        var jwt = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
                  ?? throw new InvalidOperationException("Missing 'Jwt' configuration section.");

        services
            .AddAuthentication(options =>
            {
                // AddIdentity (above) sets the cookie scheme as the default
                // authenticate/challenge scheme. This is an API, so bearer
                // tokens must be the default or [Authorize] never inspects
                // the Authorization header and instead 302s to /Account/Login.
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });

        services.AddAuthorization(o =>
        {
            o.AddPolicy("ReaderOrAbove", p => p.RequireRole(Roles.Reader, Roles.User, Roles.Admin));
            o.AddPolicy("UserOrAdmin",   p => p.RequireRole(Roles.User, Roles.Admin));
            o.AddPolicy("AdminOnly",     p => p.RequireRole(Roles.Admin));
        });

        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();

        // ── Email (2FA codes, etc.) ────────────────────────────────
        services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));
        var emailProvider = configuration[$"{EmailSettings.SectionName}:Provider"]?.ToLowerInvariant() ?? "log";
        if (emailProvider == "smtp")
            services.AddScoped<IEmailSender, SmtpEmailSender>();
        else
            services.AddScoped<IEmailSender, LogEmailSender>();

        // ── External catalog importers ─────────────────────────────
        services.Configure<ImportSettings>(configuration.GetSection(ImportSettings.SectionName));

        services.AddHttpClient<BoardgameGeekImporter>(c =>
        {
            c.Timeout = TimeSpan.FromSeconds(30);
            c.DefaultRequestHeaders.UserAgent.ParseAdd("CatalogPlatform/1.0");
        });
        services.AddHttpClient<OpenLibraryImporter>(c =>
        {
            c.Timeout = TimeSpan.FromSeconds(30);
            c.DefaultRequestHeaders.UserAgent.ParseAdd("CatalogPlatform/1.0");
        });
        services.AddHttpClient<TmdbImporter>(c =>
        {
            c.Timeout = TimeSpan.FromSeconds(30);
            c.DefaultRequestHeaders.UserAgent.ParseAdd("CatalogPlatform/1.0");
        });
        services.AddHttpClient<RawgImporter>(c =>
        {
            c.Timeout = TimeSpan.FromSeconds(30);
            c.DefaultRequestHeaders.UserAgent.ParseAdd("CatalogPlatform/1.0");
        });

        services.AddScoped<IExternalCatalogImporter>(sp => sp.GetRequiredService<BoardgameGeekImporter>());
        services.AddScoped<IExternalCatalogImporter>(sp => sp.GetRequiredService<OpenLibraryImporter>());
        services.AddScoped<IExternalCatalogImporter>(sp => sp.GetRequiredService<TmdbImporter>());
        services.AddScoped<IExternalCatalogImporter>(sp => sp.GetRequiredService<RawgImporter>());

        services.AddScoped<ICatalogImportRunner, CatalogImportRunner>();

        return services;
    }
}
