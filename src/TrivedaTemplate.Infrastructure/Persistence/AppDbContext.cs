using Microsoft.EntityFrameworkCore;
using TrivedaTemplate.Application.Abstractions;
using TrivedaTemplate.Domain.Entities;

namespace TrivedaTemplate.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options), IAppDbContext
{
    public DbSet<WorkItem> WorkItems => Set<WorkItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<WorkItem>(entity =>
        {
            entity.ToTable("work_items");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(160).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(2000);
            entity.Property(x => x.OwnerId).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => new { x.OwnerId, x.Status, x.CreatedAtUtc });
        });
    }
}
