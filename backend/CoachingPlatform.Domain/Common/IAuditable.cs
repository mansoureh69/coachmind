namespace CoachingPlatform.Domain.Common;

/// <summary>
/// Marker interface. Shadow properties (CreatedAtUtc, ModifiedAtUtc, CreatedBy, ModifiedBy)
/// are added by EF Core via AuditableEntityInterceptor — no C# members needed in the domain.
/// </summary>
public interface IAuditable;
