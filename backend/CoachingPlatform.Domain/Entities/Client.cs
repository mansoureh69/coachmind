using CoachingPlatform.Domain.Common;
using CoachingPlatform.Domain.Exceptions;
using CoachingPlatform.Domain.ValueObjects;

namespace CoachingPlatform.Domain.Entities;

/// <summary>
/// A client who belongs to a specific coach's tenant.
/// Scoped to one TenantId — clients cannot cross coach boundaries.
/// </summary>
public sealed class Client : AggregateRoot, IAuditable, ISoftDeletable
{
    public TenantId TenantId { get; private set; } = null!;
    public Email Email { get; private set; } = null!;
    public string FullName { get; private set; } = null!;
    public string? Phone { get; private set; }
    public string? Notes { get; private set; }
    public string? ClerkUserId { get; private set; }  // External auth identity

    // ── Soft Delete ──
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAtUtc { get; private set; }
    public void MarkAsDeleted() { IsDeleted = true; DeletedAtUtc = DateTime.UtcNow; }

    private Client() { }

    public static Client Register(TenantId tenantId, Email email, string fullName, string? clerkUserId = null)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Full name is required.", nameof(fullName));

        return new Client
        {
            TenantId = tenantId,
            Email = email,
            FullName = fullName,
            ClerkUserId = clerkUserId
        };
    }

    public void UpdateProfile(string fullName, string? phone, string? notes)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Full name is required.", nameof(fullName));
        FullName = fullName;
        Phone = phone;
        Notes = notes;
    }

    public void LinkClerkUser(string clerkUserId)
    {
        if (string.IsNullOrWhiteSpace(clerkUserId))
            throw new ArgumentException("Clerk user ID is required.", nameof(clerkUserId));
        ClerkUserId = clerkUserId;
    }
}
