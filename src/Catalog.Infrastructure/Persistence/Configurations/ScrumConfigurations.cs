using Catalog.Domain.Scrum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Catalog.Infrastructure.Persistence.Configurations;

public sealed class ProjectRepositoryConfiguration : IEntityTypeConfiguration<ProjectRepository>
{
    public void Configure(EntityTypeBuilder<ProjectRepository> b)
    {
        b.ToTable("ScrumRepositories");
        b.HasKey(x => x.Id);

        b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        b.Property(x => x.Key).IsRequired().HasMaxLength(50);
        b.Property(x => x.Description).IsRequired().HasMaxLength(2000);

        b.HasIndex(x => x.Key).IsUnique();
        b.HasIndex(x => x.OwnerUserId);

        b.Ignore(x => x.DomainEvents);
    }
}

public sealed class BacklogConfiguration : IEntityTypeConfiguration<Backlog>
{
    public void Configure(EntityTypeBuilder<Backlog> b)
    {
        b.ToTable("ScrumBacklogs");
        b.HasKey(x => x.Id);

        b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        b.Property(x => x.Description).IsRequired().HasMaxLength(2000);

        b.HasIndex(x => x.RepositoryId);

        b.HasOne<ProjectRepository>()
            .WithMany()
            .HasForeignKey(x => x.RepositoryId)
            .OnDelete(DeleteBehavior.Cascade);

        b.Ignore(x => x.DomainEvents);
    }
}

public sealed class BoardConfiguration : IEntityTypeConfiguration<Board>
{
    public void Configure(EntityTypeBuilder<Board> b)
    {
        b.ToTable("ScrumBoards");
        b.HasKey(x => x.Id);

        b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        b.Property(x => x.Description).IsRequired().HasMaxLength(2000);

        b.HasIndex(x => x.RepositoryId);

        b.HasOne<ProjectRepository>()
            .WithMany()
            .HasForeignKey(x => x.RepositoryId)
            .OnDelete(DeleteBehavior.Cascade);

        b.OwnsMany(x => x.Columns, c =>
        {
            c.ToTable("ScrumBoardColumns");
            c.WithOwner().HasForeignKey("BoardId");
            c.HasKey("BoardId", "Key");

            c.Property(x => x.Key).HasColumnName("ColumnKey").IsRequired().HasMaxLength(50);
            c.Property(x => x.Name).IsRequired().HasMaxLength(100);
            c.Property(x => x.Order);
            c.Property(x => x.WipLimit);
        });
        b.Navigation(x => x.Columns).HasField("_columns").UsePropertyAccessMode(PropertyAccessMode.Field);

        b.Ignore(x => x.DomainEvents);
    }
}

public sealed class WorkItemConfiguration : IEntityTypeConfiguration<WorkItem>
{
    public void Configure(EntityTypeBuilder<WorkItem> b)
    {
        b.ToTable("ScrumWorkItems");
        b.HasKey(x => x.Id);

        b.Property(x => x.Title).IsRequired().HasMaxLength(200);
        b.Property(x => x.Description).IsRequired().HasMaxLength(4000);
        b.Property(x => x.Status).IsRequired().HasMaxLength(50);
        b.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
        b.Property(x => x.Priority).HasConversion<string>().HasMaxLength(20);

        b.Property(x => x.ParentId);

        b.Property(x => x.PercentComplete).HasDefaultValue(0);
        b.Property(x => x.StartDateUtc);
        b.Property(x => x.DueDateUtc);
        b.Property(x => x.SprintId);

        b.HasIndex(x => x.RepositoryId);
        b.HasIndex(x => x.BacklogId);
        b.HasIndex(x => x.ParentId);
        b.HasIndex(x => x.SprintId);
        b.HasIndex(x => new { x.RepositoryId, x.Status });

        b.HasOne<ProjectRepository>()
            .WithMany()
            .HasForeignKey(x => x.RepositoryId)
            .OnDelete(DeleteBehavior.Cascade);

        b.HasOne<Backlog>()
            .WithMany()
            .HasForeignKey(x => x.BacklogId)
            .OnDelete(DeleteBehavior.SetNull);

        b.HasOne<WorkItem>()
            .WithMany()
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.SetNull);

        b.HasOne<Sprint>()
            .WithMany()
            .HasForeignKey(x => x.SprintId)
            .OnDelete(DeleteBehavior.SetNull);

        b.OwnsMany(x => x.CommitLinks, c =>
        {
            c.ToTable("ScrumWorkItemCommitLinks");
            c.WithOwner().HasForeignKey("WorkItemId");
            c.HasKey("WorkItemId", "Id");

            c.Property(x => x.Id).ValueGeneratedNever();
            c.Property(x => x.Sha).IsRequired().HasMaxLength(40);
            c.Property(x => x.Message).HasMaxLength(2000);
            c.Property(x => x.Url).HasMaxLength(2000);
            c.Property(x => x.Author).HasMaxLength(200);
        });
        b.Navigation(x => x.CommitLinks).HasField("_commitLinks").UsePropertyAccessMode(PropertyAccessMode.Field);

        b.OwnsMany(x => x.Dependencies, d =>
        {
            d.ToTable("ScrumWorkItemDependencies");
            d.WithOwner().HasForeignKey("WorkItemId");
            d.HasKey("WorkItemId", "Id");

            d.Property(x => x.Id).ValueGeneratedNever();
            d.Property(x => x.DependsOnWorkItemId).IsRequired();
            d.HasIndex(x => x.DependsOnWorkItemId);
        });
        b.Navigation(x => x.Dependencies).HasField("_dependencies").UsePropertyAccessMode(PropertyAccessMode.Field);

        b.Ignore(x => x.DomainEvents);
    }
}

public sealed class SprintConfiguration : IEntityTypeConfiguration<Sprint>
{
    public void Configure(EntityTypeBuilder<Sprint> b)
    {
        b.ToTable("ScrumSprints");
        b.HasKey(x => x.Id);

        b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        b.Property(x => x.Goal).IsRequired().HasMaxLength(2000);

        b.HasIndex(x => x.RepositoryId);

        b.HasOne<ProjectRepository>()
            .WithMany()
            .HasForeignKey(x => x.RepositoryId)
            .OnDelete(DeleteBehavior.Cascade);

        b.Ignore(x => x.DomainEvents);
    }
}
