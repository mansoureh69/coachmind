using CoachingPlatform.Application.Interfaces;
using CoachingPlatform.Domain.Entities;
using CoachingPlatform.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CoachingPlatform.Infrastructure.Persistence.Repositories;

internal sealed class ClientRepository(CoachingPlatformDbContext context)
    : Repository<Client>(context), IClientRepository
{
    public async Task<Client?> GetByEmailAsync(TenantId tenantId, Email email, CancellationToken ct = default)
        => await DbSet.FirstOrDefaultAsync(
            c => EF.Property<Guid>(c, "TenantIdValue") == tenantId.Value
              && c.Email.Value == email.Value, ct);

    public async Task<IReadOnlyList<Client>> GetByTenantAsync(TenantId tenantId, CancellationToken ct = default)
        => await DbSet
            .Where(c => EF.Property<Guid>(c, "TenantIdValue") == tenantId.Value)
            .ToListAsync(ct);
}
