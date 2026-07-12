using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Catalog.Application.Imports;
using Catalog.Domain.ComputerGames;
using Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Catalog.Infrastructure.Imports;

public sealed class RawgImporter : IExternalCatalogImporter
{
    private const string Source = "RAWG";
    private readonly HttpClient _http;
    private readonly CatalogDbContext _db;
    private readonly ImportSettings _settings;
    private readonly ILogger<RawgImporter> _logger;

    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public RawgImporter(
        HttpClient http,
        CatalogDbContext db,
        IOptions<ImportSettings> settings,
        ILogger<RawgImporter> logger)
    {
        _http = http;
        _db = db;
        _settings = settings.Value;
        _logger = logger;
    }

    public string SourceName => "RAWG";

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_settings.Rawg.ApiKey);

    public async Task<int> ImportAsync(CancellationToken ct = default)
    {
        if (!IsConfigured)
        {
            _logger.LogInformation("RAWG: API key not configured, skipping computer game import.");
            return 0;
        }

        if (await _db.ComputerGames.AnyAsync(g => g.ExternalSource == Source, ct))
        {
            _logger.LogInformation("RAWG: already imported, skipping.");
            return 0;
        }

        var key = _settings.Rawg.ApiKey!;
        var size = _settings.MaxItemsPerSource;

        // /games is paginated 20-per-page by default; ask for more in one shot.
        var url = $"{_settings.Rawg.BaseUrl}/games?key={key}&page_size={size}&ordering=-rating";
        var resp = await _http.GetAsync(url, ct);
        if (!resp.IsSuccessStatusCode)
        {
            _logger.LogWarning("RAWG returned {Status}", resp.StatusCode);
            return 0;
        }

        var payload = JsonSerializer.Deserialize<RawgList>(await resp.Content.ReadAsStringAsync(ct), Json);
        if (payload?.Results is null) return 0;

        var imported = 0;
        foreach (var g in payload.Results)
        {
            if (string.IsNullOrWhiteSpace(g.Name)) continue;

            try
            {
                var year = ParseYear(g.Released);
                var platform = g.Platforms?.FirstOrDefault()?.Platform?.Name ?? "PC";
                var genre = g.Genres?.FirstOrDefault()?.Name;
                var rating = g.Rating > 0 ? g.Rating * 2 : (double?)null; // RAWG is 0-5; scale to 0-10

                var game = ComputerGame.Create(
                    title: g.Name,
                    studio: "Unknown",         // /games doesn't include developers; would need /games/{id}
                    platform: platform,
                    releaseYear: year,
                    genre: genre,
                    description: null,         // need /games/{id} for description
                    imageUrl: g.BackgroundImage,
                    rating: rating,
                    externalId: g.Id.ToString(CultureInfo.InvariantCulture),
                    externalSource: Source);

                _db.ComputerGames.Add(game);
                imported++;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "RAWG: failed to import {Title}; skipping.", g.Name);
            }
        }

        await _db.SaveChangesAsync(ct);
        _logger.LogInformation("RAWG: imported {Count} computer games.", imported);
        return imported;
    }

    private static int ParseYear(string? released)
    {
        if (DateOnly.TryParse(released, out var d)) return d.Year;
        return DateTime.UtcNow.Year;
    }

    private sealed class RawgList
    {
        public List<RawgGame>? Results { get; set; }
    }

    private sealed class RawgGame
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Released { get; set; }
        [JsonPropertyName("background_image")] public string? BackgroundImage { get; set; }
        public double Rating { get; set; }
        public List<RawgPlatformWrap>? Platforms { get; set; }
        public List<RawgGenre>? Genres { get; set; }
    }

    private sealed class RawgPlatformWrap
    {
        public RawgPlatform? Platform { get; set; }
    }

    private sealed class RawgPlatform
    {
        public string? Name { get; set; }
    }

    private sealed class RawgGenre
    {
        public string? Name { get; set; }
    }
}
