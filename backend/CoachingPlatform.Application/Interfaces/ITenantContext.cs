using CoachingPlatform.Domain.ValueObjects;

namespace CoachingPlatform.Application.Interfaces;

public interface ITenantContext
{
    TenantId Current { get; }
    bool IsResolved { get; }
}
