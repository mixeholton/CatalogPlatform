using Catalog.Domain.CatalogVerticalNames;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Catalog.Infrastructure.Persistence.Configurations;

public sealed class CatalogVerticalNameConfiguration : IEntityTypeConfiguration<CatalogVerticalName>
{
    public void Configure(EntityTypeBuilder<CatalogVerticalName> b)
    {
        b.ToTable("CatalogVerticalPlural");
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).IsRequired().HasMaxLength(200);
        b.Property(x => x.Description).HasMaxLength(4000);
        b.Property(x => x.Genre).HasMaxLength(60);
        b.Property(x => x.ImageUrl).HasMaxLength(500);
        b.Property(x => x.ExternalId).HasMaxLength(64);
        b.Property(x => x.ExternalSource).HasMaxLength(32);
        b.HasIndex(x => x.Title);
        b.HasIndex(x => new { x.ExternalSource, x.ExternalId });
        b.Ignore(x => x.DomainEvents);
    }
}
