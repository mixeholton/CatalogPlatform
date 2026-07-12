using System.Collections.Concurrent;
using Catalog.Application.Email;
using Catalog.Application.Imports;
using Catalog.Infrastructure.Imports;
using Catalog.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Catalog.IntegrationTests;

/// <summary>
/// Hosts the real API in-process with the only two things swapped:
///   • DbContext → in-memory SQLite (one DB per factory)
///   • IEmailSender → a capturing version so 2FA tests can read codes
///   • CatalogImportRunner → a no-op (we don't want to hit real external APIs)
///
/// The full middleware pipeline, MediatR pipeline, validation, JWT auth,
/// and JSON serialization all run for real.
/// </summary>
public sealed class CatalogApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection;
    public CapturingEmailSender Emails { get; } = new();

    public CatalogApiFactory()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // Swap DbContext for in-memory SQLite.
            RemoveDescriptors<DbContextOptions<CatalogDbContext>>(services);
            services.AddDbContext<CatalogDbContext>(o => o.UseSqlite(_connection));

            // Swap email sender for a capturing one (so 2FA tests can read the code).
            RemoveDescriptors<IEmailSender>(services);
            services.AddScoped<IEmailSender>(_ => Emails);

            // Replace import runner with a no-op so tests don't try to hit BGG / TMDb / RAWG.
            RemoveDescriptors<ICatalogImportRunner>(services);
            services.AddScoped<ICatalogImportRunner, NoopImportRunner>();

            // Also remove the concrete importer registrations so DI doesn't try to instantiate them.
            RemoveDescriptors<IExternalCatalogImporter>(services);
        });
    }

    private static void RemoveDescriptors<T>(IServiceCollection services)
    {
        var matches = services.Where(d => d.ServiceType == typeof(T)).ToList();
        foreach (var m in matches) services.Remove(m);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _connection.Dispose();
    }
}

/// <summary>Captures sent emails so tests can read 2FA codes etc.</summary>
public sealed class CapturingEmailSender : IEmailSender
{
    public ConcurrentBag<SentEmail> Sent { get; } = new();

    public Task SendAsync(string toEmail, string subject, string body, CancellationToken ct = default)
    {
        Sent.Add(new SentEmail(toEmail, subject, body, DateTime.UtcNow));
        return Task.CompletedTask;
    }

    public SentEmail? LastFor(string email) =>
        Sent.Where(e => e.To == email).OrderByDescending(e => e.SentUtc).FirstOrDefault();

    public string? ExtractSixDigitCodeFor(string email)
    {
        var msg = LastFor(email);
        if (msg is null) return null;

        // The body contains "Your verification code is: 123456"
        var match = System.Text.RegularExpressions.Regex.Match(msg.Body, @"\b(\d{6})\b");
        return match.Success ? match.Value : null;
    }
}

public sealed record SentEmail(string To, string Subject, string Body, DateTime SentUtc);

internal sealed class NoopImportRunner : ICatalogImportRunner
{
    public Task RunAsync(CancellationToken ct = default) => Task.CompletedTask;
}
