namespace Catalog.Infrastructure.Identity;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string SigningKey { get; set; } = default!;
    public string Issuer { get; set; } = "catalog-api";
    public string Audience { get; set; } = "catalog-clients";
    public int AccessMinutes { get; set; } = 30;
    public int RefreshDays { get; set; } = 14;
}
