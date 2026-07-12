using Catalog.Application.Imports;
using Microsoft.Extensions.Logging;

namespace Catalog.Infrastructure.Imports;

public interface ICatalogImportRunner
{
    Task RunAsync(CancellationToken ct = default);
}

public sealed class CatalogImportRunner : ICatalogImportRunner
{
    private readonly IEnumerable<IExternalCatalogImporter> _importers;
    private readonly ILogger<CatalogImportRunner> _logger;

    public CatalogImportRunner(
        IEnumerable<IExternalCatalogImporter> importers,
        ILogger<CatalogImportRunner> logger)
    {
        _importers = importers;
        _logger = logger;
    }

    public async Task RunAsync(CancellationToken ct = default)
    {
        foreach (var importer in _importers)
        {
            try
            {
                if (!importer.IsConfigured)
                {
                    _logger.LogInformation("{Source}: not configured, skipping.", importer.SourceName);
                    continue;
                }

                await importer.ImportAsync(ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Source}: import failed.", importer.SourceName);
            }
        }
    }
}
