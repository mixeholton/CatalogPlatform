namespace Catalog.Infrastructure.Imports;

public sealed class ImportSettings
{
    public const string SectionName = "Imports";

    public bool RunOnStartup { get; set; } = true;
    public int MaxItemsPerSource { get; set; } = 24;

    public TmdbSettings Tmdb { get; set; } = new();
    public RawgSettings Rawg { get; set; } = new();
    public BggSettings Bgg { get; set; } = new();
    public OpenLibrarySettings OpenLibrary { get; set; } = new();
}

public sealed class TmdbSettings
{
    /// <summary>TMDb API v3 key. Leave empty to skip movie import.</summary>
    public string? ApiKey { get; set; }
    public string BaseUrl { get; set; } = "https://api.themoviedb.org/3";
    public string ImageBaseUrl { get; set; } = "https://image.tmdb.org/t/p/w500";
}

public sealed class RawgSettings
{
    /// <summary>RAWG API key. Leave empty to skip game import.</summary>
    public string? ApiKey { get; set; }
    public string BaseUrl { get; set; } = "https://api.rawg.io/api";
}

public sealed class BggSettings
{
    public string BaseUrl { get; set; } = "https://boardgamegeek.com/xmlapi2";
}

public sealed class OpenLibrarySettings
{
    public string BaseUrl { get; set; } = "https://openlibrary.org";
    public string CoverBaseUrl { get; set; } = "https://covers.openlibrary.org/b/id";
}
