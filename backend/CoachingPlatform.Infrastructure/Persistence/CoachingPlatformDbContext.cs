using CoachingPlatform.Domain.Common;
using CoachingPlatform.Domain.Entities;
using CoachingPlatform.Domain.ValueObjects;
using CoachingPlatform.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace CoachingPlatform.Infrastructure.Persistence;

public sealed class CoachingPlatformDbContext(DbContextOptions<CoachingPlatformDbContext> options)
    : DbContext(options)
{
    // ── Only AggregateRoot DbSets are exposed ──────────────────────────────
    public DbSet<Coach> Coaches => Set<Coach>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<CoachingSession> Sessions => Set<CoachingSession>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Picks up all IEntityTypeConfiguration<T> in this assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CoachingPlatformDbContext).Assembly);

        // ── Global query filters ───────────────────────────────────────────
        // Soft-delete: never return logically deleted rows
        modelBuilder.Entity<Coach>().HasQueryFilter(c => !c.IsDeleted);
        modelBuilder.Entity<Client>().HasQueryFilter(c => !c.IsDeleted);
        modelBuilder.Entity<Course>().HasQueryFilter(c => !c.IsDeleted);

        // ── Shadow audit properties on all IAuditable entities ────────────
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(IAuditable).IsAssignableFrom(entityType.ClrType)) continue;

            modelBuilder.Entity(entityType.ClrType).Property<DateTime>("CreatedAtUtc");
            modelBuilder.Entity(entityType.ClrType).Property<string>("CreatedBy").HasMaxLength(256);
            modelBuilder.Entity(entityType.ClrType).Property<DateTime?>("ModifiedAtUtc");
            modelBuilder.Entity(entityType.ClrType).Property<string?>("ModifiedBy").HasMaxLength(256);
        }
    }
}
