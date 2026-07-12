using System.Text.Json;
using System.Text.Json.Serialization;
using Catalog.Application.Imports;
using Catalog.Domain.Books;
using Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Catalog.Infrastructure.Imports;

public sealed class OpenLibraryImporter : IExternalCatalogImporter
{
    private const string Source = "OpenLibrary";
    private readonly HttpClient _http;
    private readonly CatalogDbContext _db;
    private readonly ImportSettings _settings;
    private readonly ILogger<OpenLibraryImporter> _logger;

    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNameCaseInsensitive = true
    };

    // A few "trending" topics to pull a varied seed list.
    private static readonly string[] SeedQueries = { "science fiction", "fantasy", "history", "philosophy" };

    public OpenLibraryImporter(
        HttpClient http,
        CatalogDbContext db,
        IOptions<ImportSettings> settings,
        ILogger<OpenLibraryImporter> logger)
    {
        _http = http;
        _db = db;
        _settings = settings.Value;
        _logger = logger;
    }

    public string SourceName => "Open Library";

    public bool IsConfigured => true;

    public async Task<int> ImportAsync(CancellationToken ct = default)
    {
        if (await _db.Books.AnyAsync(b => b.ExternalSource == Source, ct))
        {
            _logger.LogInformation("OpenLibrary: already imported, skipping.");
            return 0;
        }

        var perQuery = Math.Max(1, _settings.MaxItemsPerSource / SeedQueries.Length);
        var imported = 0;

        foreach (var topic in SeedQueries)
        {
            try
            {
                var url = $"{_settings.OpenLibrary.BaseUrl}/search.json?subject={Uri.EscapeDataString(topic)}&limit={perQuery}";
                var resp = await _http.GetAsync(url, ct);
                if (!resp.IsSuccessStatusCode)
                {
                    _logger.LogWarning("OpenLibrary {Topic} returned {Status}", topic, resp.StatusCode);
                    continue;
                }

                var json = await resp.Content.ReadAsStringAsync(ct);
                var payload = JsonSerializer.Deserialize<OlSearchResult>(json, Json);
                if (payload?.Docs is null) continue;

                foreach (var doc in payload.Docs)
                {
                    if (string.IsNullOrWhiteSpace(doc.Title)) continue;

                    var key = doc.Key ?? doc.CoverEditionKey ?? Guid.NewGuid().ToString();
                    if (await _db.Books.AnyAsync(b => b.ExternalSource == Source && b.ExternalId == key, ct))
                        continue;

                    var author = doc.AuthorName?.FirstOrDefault() ?? "Unknown";
                    var image = doc.CoverI.HasValue
                        ? $"{_settings.OpenLibrary.CoverBaseUrl}/{doc.CoverI}-L.jpg"
                        : null;

                    var book = Book.Create(
                        title: doc.Title,
                        author: author,
                        genre: Capitalize(topic),
                        isbn: doc.Isbn?.FirstOrDefault(),
                        publishedYear: doc.FirstPublishYear,
                        pages: doc.NumberOfPagesMedian,
                        description: null, // OL search.json doesn't return descriptions
                        imageUrl: image,
                        rating: null,
                        externalId: key,
                        externalSource: Source);

                    _db.Books.Add(book);
                    imported++;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "OpenLibrary {Topic} import failed; continuing.", topic);
            }
        }

        await _db.SaveChangesAsync(ct);
        _logger.LogInformation("OpenLibrary: imported {Count} books.", imported);
        return imported;
    }

    private static string Capitalize(string s) =>
        string.IsNullOrEmpty(s) ? s : char.ToUpper(s[0]) + s[1..];

    private sealed class OlSearchResult
    {
        [JsonPropertyName("docs")] public List<OlDoc>? Docs { get; set; }
    }

    private sealed class OlDoc
    {
        [JsonPropertyName("key")]                 public string? Key { get; set; }
        [JsonPropertyName("title")]               public string? Title { get; set; }
        [JsonPropertyName("author_name")]         public List<string>? AuthorName { get; set; }
        [JsonPropertyName("first_publish_year")]  public int? FirstPublishYear { get; set; }
        [JsonPropertyName("number_of_pages_median")] public int? NumberOfPagesMedian { get; set; }
        [JsonPropertyName("cover_i")]             public int? CoverI { get; set; }
        [JsonPropertyName("cover_edition_key")]   public string? CoverEditionKey { get; set; }
        [JsonPropertyName("isbn")]                public List<string>? Isbn { get; set; }
    }
}
