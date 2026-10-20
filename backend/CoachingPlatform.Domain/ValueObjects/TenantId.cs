using CoachingPlatform.Domain.Exceptions;

namespace CoachingPlatform.Domain.ValueObjects;

/// <summary>
/// Strongly-typed tenant identifier that wraps a Guid.
/// Used on every entity to enforce multi-tenant data isolation via EF Core Global Query Filters.
/// </summary>
public record TenantId
{
    public Guid Value { get; }

    public TenantId(Guid value)
    {
        if (value == Guid.Empty)
            throw new DomainException("TenantId cannot be empty.");
        Value = value;
    }

    public static implicit operator Guid(TenantId id) => id.Value;
    public override string ToString() => Value.ToString();
}
