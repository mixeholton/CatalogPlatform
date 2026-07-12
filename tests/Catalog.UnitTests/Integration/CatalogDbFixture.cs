using Catalog.Application.Common;
using Catalog.Infrastructure.Persistence;
using MediatR;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace Catalog.UnitTests.Integration;

/// <summary>
/// Creates a fresh in-memory SQLite database with the full EF model + Identity tables.
/// Each test instantiates this fixture, gets a clean DB, disposes it.
/// </summary>
public sealed class CatalogDbFixture : IDisposable
{
    private readonly SqliteConnection _connection;
    public CatalogDbContext Db { get; }

    public CatalogDbFixture()
    {
        // ":memory:" + a single open connection = a private in-memory DB
        // that lives as long as the connection.
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<CatalogDbContext>()
            .UseSqlite(_connection)
            .Options;

        Db = new CatalogDbContext(options, Substitute.For<IPublisher>());
        Db.Database.EnsureCreated();
    }

    public IReadOnlyDbContext ReadOnly => Db;

    public void Dispose()
    {
        Db.Dispose();
        _connection.Dispose();
    }
}
