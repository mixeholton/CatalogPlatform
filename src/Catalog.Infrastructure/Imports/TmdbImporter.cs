using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Catalog.Application.Imports;
using Catalog.Domain.Movies;
using Catalog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Catalog.Infrastructure.Imports;

public sealed class TmdbImporter : IExternalCatalogImporter
{
    private const string Source = "TMDb";
    private readonly HttpClient _http;
    private readonly CatalogDbContext _db;
    private readonly ImportSettings _settings;
    private readonly ILogger<TmdbImporter> _logger;

    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public TmdbImporter(
        HttpClient http,
        CatalogDbContext db,
        IOptions<ImportSettings> settings,
        ILogger<TmdbImporter> logger)
    {
        _http = http;
        _db = db;
        _settings = settings.Value;
        _logger = logger;
    }

    public string SourceName => "TMDb";

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_settings.Tmdb.ApiKey);

    public async Task<int> ImportAsync(CancellationToken ct = default)
    {
        if (!IsConfigured)
        {
            _logger.LogInformation("TMDb: API key not configured, skipping movie import.");
            return 0;
        }

        if (await _db.Movies.AnyAsync(m => m.ExternalSource == Source, ct))
        {
            _logger.LogInformation("TMDb: already imported, skipping.");
            return 0;
        }

        var key = _settings.Tmdb.ApiKey!;
        var imgBase = _settings.Tmdb.ImageBaseUrl;

        // Fetch popular movies + the genre dictionary in parallel.
        var genresTask = _http.GetAsync($"{_settings.Tmdb.BaseUrl}/genre/movie/list?api_key={key}", ct);
        var popularTask = _http.GetAsync($"{_settings.Tmdb.BaseUrl}/movie/popular?api_key={key}&page=1", ct);

        await Task.WhenAll(genresTask, popularTask);

        var genresJson = await (await genresTask).Content.ReadAsStringAsync(ct);
        var popularJson = await (await popularTask).Content.ReadAsStringAsync(ct);

        var genres = JsonSerializer.Deserialize<TmdbGenreList>(genresJson, Json)?.Genres
                    ?.ToDictionary(g => g.Id, g => g.Name)
                    ?? new();

        var popular = JsonSerializer.Deserialize<TmdbMovieList>(popularJson, Json);
        if (popular?.Results is null) return 0;

        var imported = 0;
        var max = _settings.MaxItemsPerSource;

        foreach (var m in popular.Results.Take(max))
        {
            if (string.IsNullOrWhiteSpace(m.Title)) continue;

            try
            {
                // Fetch /movie/{id}?append_to_response=credits for runtime + director.
                var detailResp = await _http.GetAsync(
                    $"{_settings.Tmdb.BaseUrl}/movie/{m.Id}?api_key={key}&append_to_response=credits", ct);

                if (!detailResp.IsSuccessStatusCode) continue;

                var detail = JsonSerializer.Deserialize<TmdbMovieDetail>(
                    await detailResp.Content.ReadAsStringAsync(ct), Json);
                if (detail is null) continue;

                var director = detail.Credits?.Crew?.FirstOrDefault(c => c.Job == "Director")?.Name ?? "Unknown";
                var year = ParseYear(detail.ReleaseDate);
                var runtime = TimeSpan.FromMinutes(Math.Max(1, detail.Runtime ?? 90));
                var genre = detail.Genres?.FirstOrDefault()?.Name
                            ?? m.GenreIds?.Select(id => genres.GetValueOrDefault(id)).FirstOrDefault(n => n is not null)
                            ?? "Drama";

                var image = string.IsNullOrWhiteSpace(detail.PosterPath) ? null : $"{imgBase}{detail.PosterPath}";

                var movie = Movie.Create(
                    title: detail.Title!,
                    director: director,
                    releaseYear: year,
                    runtime: runtime,
                    genre: genre,
                    description: detail.Overview,
                    imageUrl: image,
                    rating: detail.VoteAverage,
                    externalId: detail.Id.ToString(CultureInfo.InvariantCulture),
                    externalSource: Source);

                _db.Movies.Add(movie);
                imported++;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "TMDb: failed to import {Title}; skipping.", m.Title);
            }
        }

        await _db.SaveChangesAsync(ct);
        _logger.LogInformation("TMDb: imported {Count} movies.", imported);
        return imported;
    }

    private static int ParseYear(string? releaseDate)
    {
        if (DateOnly.TryParse(releaseDate, out var d)) return d.Year;
        return DateTime.UtcNow.Year;
    }

    private sealed class TmdbGenreList
    {
        public List<TmdbGenre>? Genres { get; set; }
    }

    private sealed class TmdbGenre
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }

    private sealed class TmdbMovieList
    {
        public List<TmdbMovie>? Results { get; set; }
    }

    private sealed class TmdbMovie
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        [JsonPropertyName("genre_ids")] public List<int>? GenreIds { get; set; }
    }

    private sealed class TmdbMovieDetail
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Overview { get; set; }
        public List<TmdbGenre>? Genres { get; set; }
        public int? Runtime { get; set; }
        [JsonPropertyName("release_date")] public string? ReleaseDate { get; set; }
        [JsonPropertyName("poster_path")]  public string? PosterPath { get; set; }
        [JsonPropertyName("vote_average")] public double? VoteAverage { get; set; }
        public TmdbCredits? Credits { get; set; }
    }

    private sealed class TmdbCredits
    {
        public List<TmdbCrew>? Crew { get; set; }
    }

    private sealed class TmdbCrew
    {
        public string? Name { get; set; }
        public string? Job { get; set; }
    }
}
