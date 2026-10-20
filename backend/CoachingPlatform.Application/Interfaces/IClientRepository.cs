using CoachingPlatform.Domain.Entities;
using CoachingPlatform.Domain.ValueObjects;

namespace CoachingPlatform.Application.Interfaces;

public interface IClientRepository : IRepository<Client>
{
    Task<Client?> GetByEmailAsync(TenantId tenantId, Email email, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Client>> GetByTenantAsync(TenantId tenantId, CancellationToken cancellationToken = default);
}
