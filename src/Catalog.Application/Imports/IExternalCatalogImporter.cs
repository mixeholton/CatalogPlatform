namespace Catalog.Application.Imports;

/// <summary>
/// Imports a batch of items from an external API into the local catalog.
/// Implementations are skipped silently when their API isn't configured.
/// </summary>
public interface IExternalCatalogImporter
{
    /// <summary>Human-readable name for logging.</summary>
    string SourceName { get; }

    /// <summary>True when the importer is configured (API key present, etc.).</summary>
    bool IsConfigured { get; }

    /// <summary>Imports items if the local catalog is empty for this source.</summary>
    Task<int> ImportAsync(CancellationToken ct = default);
}
