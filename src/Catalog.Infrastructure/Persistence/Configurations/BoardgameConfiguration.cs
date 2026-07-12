using Catalog.Domain.Boardgames;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Catalog.Infrastructure.Persistence.Configurations;

public sealed class BoardgameConfiguration : IEntityTypeConfiguration<Boardgame>
{
    public void Configure(EntityTypeBuilder<Boardgame> b)
    {
        b.ToTable("Boardgames");
        b.HasKey(x => x.Id);

        b.Property(x => x.Title).IsRequired().HasMaxLength(200);
        b.Property(x => x.Description).IsRequired().HasMaxLength(4000);
        b.Property(x => x.Designer).HasMaxLength(120);
        b.Property(x => x.Publisher).HasMaxLength(120);
        b.Property(x => x.ImageUrl).HasMaxLength(500);
        b.Property(x => x.ExternalId).HasMaxLength(64);
        b.Property(x => x.ExternalSource).HasMaxLength(32);

        b.OwnsOne(x => x.Players, p =>
        {
            p.Property(r => r.Min).HasColumnName("MinPlayers");
            p.Property(r => r.Max).HasColumnName("MaxPlayers");
        });
        b.Navigation(x => x.Players).IsRequired();

        b.OwnsOne(x => x.Price, p =>
        {
            p.Property(m => m.Amount).HasColumnName("PriceAmount").HasPrecision(18, 2);
            p.Property(m => m.Currency).HasColumnName("PriceCurrency").HasMaxLength(3);
        });
        b.Navigation(x => x.Price).IsRequired();

        b.HasIndex(x => x.Title);
        b.HasIndex(x => new { x.ExternalSource, x.ExternalId });

        b.Ignore(x => x.DomainEvents);
    }
}
