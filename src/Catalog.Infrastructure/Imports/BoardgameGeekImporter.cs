using System.Globalization;
using System.Xml.Linq;
using Catalog.Application.Imports;
using Catalog.Domain.Boardgames;
using Catalog.Domain.Common.ValueObjects;
using Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Catalog.Infrastructure.Imports;

public sealed class BoardgameGeekImporter : IExternalCatalogImporter
{
    private const string Source = "BGG";
    private readonly HttpClient _http;
    private readonly CatalogDbContext _db;
    private readonly ImportSettings _settings;
    private readonly ILogger<BoardgameGeekImporter> _logger;

    public BoardgameGeekImporter(
        HttpClient http,
        CatalogDbContext db,
        IOptions<ImportSettings> settings,
        ILogger<BoardgameGeekImporter> logger)
    {
        _http = http;
        _db = db;
        _settings = settings.Value;
        _logger = logger;
    }

    public string SourceName => "BoardGameGeek";

    // BGG has no API key — always configured.
    public bool IsConfigured => true;

    public async Task<int> ImportAsync(CancellationToken ct = default)
    {
        // Skip if we already imported from this source.
        if (await _db.Boardgames.AnyAsync(b => b.ExternalSource == Source, ct))
        {
            _logger.LogInformation("BGG: already imported, skipping.");
            return 0;
        }

        var max = _settings.MaxItemsPerSource;

        // 1. Fetch the "hot" list — top trending games.
        var hotUrl = $"{_settings.Bgg.BaseUrl}/hot?type=boardgame";
        var hotResp = await _http.GetAsync(hotUrl, ct);
        if (!hotResp.IsSuccessStatusCode)
        {
            _logger.LogWarning("BGG hot list returned {Status}", hotResp.StatusCode);
            return 0;
        }

        var hotXml = XDocument.Parse(await hotResp.Content.ReadAsStringAsync(ct));
        var ids = hotXml.Descendants("item")
            .Select(x => x.Attribute("id")?.Value)
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Take(max)
            .ToList();

        if (ids.Count == 0) return 0;

        // 2. Fetch details for all in one call.
        var thingUrl = $"{_settings.Bgg.BaseUrl}/thing?id={string.Join(',', ids)}&stats=1";
        var thingResp = await _http.GetAsync(thingUrl, ct);
        if (!thingResp.IsSuccessStatusCode)
        {
            _logger.LogWarning("BGG thing details returned {Status}", thingResp.StatusCode);
            return 0;
        }

        var thingXml = XDocument.Parse(await thingResp.Content.ReadAsStringAsync(ct));

        var imported = 0;
        foreach (var item in thingXml.Descendants("item"))
        {
            try
            {
                var id = item.Attribute("id")?.Value ?? "";
                var title = item.Elements("name").FirstOrDefault(n => n.Attribute("type")?.Value == "primary")?.Attribute("value")?.Value
                            ?? item.Element("name")?.Attribute("value")?.Value
                            ?? "Unknown";

                var description = item.Element("description")?.Value ?? "";
                description = System.Net.WebUtility.HtmlDecode(description).Trim();
                if (description.Length > 4000) description = description[..3997] + "…";

                var year = ParseInt(item.Element("yearpublished")?.Attribute("value")?.Value);
                var minPlayers = ParseInt(item.Element("minplayers")?.Attribute("value")?.Value) ?? 1;
                var maxPlayers = ParseInt(item.Element("maxplayers")?.Attribute("value")?.Value) ?? minPlayers;
                if (maxPlayers < minPlayers) maxPlayers = minPlayers;
                var playTime = ParseInt(item.Element("playingtime")?.Attribute("value")?.Value) ?? 60;
                if (playTime <= 0) playTime = 60;

                var imageUrl = item.Element("image")?.Value
                            ?? item.Element("thumbnail")?.Value;

                var ratingStr = item.Descendants("average").FirstOrDefault()?.Attribute("value")?.Value;
                var rating = double.TryParse(ratingStr, NumberStyles.Any, CultureInfo.InvariantCulture, out var r) ? r : (double?)null;

                var designer = item.Elements("link")
                    .FirstOrDefault(l => l.Attribute("type")?.Value == "boardgamedesigner")
                    ?.Attribute("value")?.Value;

                var publisher = item.Elements("link")
                    .FirstOrDefault(l => l.Attribute("type")?.Value == "boardgamepublisher")
                    ?.Attribute("value")?.Value;

                var bg = Boardgame.Create(
                    title,
                    description,
                    new PlayerRange(minPlayers, maxPlayers),
                    TimeSpan.FromMinutes(playTime),
                    Money.Eur(0m),
                    designer,
                    publisher,
                    year,
                    imageUrl,
                    rating,
                    id,
                    Source);

                _db.Boardgames.Add(bg);
                imported++;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "BGG: failed to import an item; skipping.");
            }
        }

        await _db.SaveChangesAsync(ct);
        _logger.LogInformation("BGG: imported {Count} boardgames.", imported);
        return imported;
    }

    private static int? ParseInt(string? s) =>
        int.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : null;
}
