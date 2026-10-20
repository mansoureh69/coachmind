using CoachingPlatform.Application.Interfaces;
using CoachingPlatform.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CoachingPlatform.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Stamps CreatedAtUtc / ModifiedAtUtc / CreatedBy / ModifiedBy on all
/// IAuditable entities via EF shadow properties.
/// Must run AFTER SoftDeleteInterceptor.
/// </summary>
public sealed class AuditableEntityInterceptor(ICurrentUserService currentUser)
    : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData, InterceptionResult<int> result)
    {
        StampAuditProperties(eventData.Context!);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        StampAuditProperties(eventData.Context!);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void StampAuditProperties(DbContext context)
    {
        var now = DateTime.UtcNow;
        var user = currentUser.UserId ?? "system";

        foreach (var entry in context.ChangeTracker.Entries<IAuditable>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Property("CreatedAtUtc").CurrentValue = now;
                entry.Property("CreatedBy").CurrentValue = user;
            }

            if (entry.State is EntityState.Added or EntityState.Modified)
            {
                entry.Property("ModifiedAtUtc").CurrentValue = now;
                entry.Property("ModifiedBy").CurrentValue = user;
            }
        }
    }
}
