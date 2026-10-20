using CoachingPlatform.Domain.Common;
using CoachingPlatform.Domain.Enums;
using CoachingPlatform.Domain.Events;
using CoachingPlatform.Domain.Exceptions;
using CoachingPlatform.Domain.ValueObjects;

namespace CoachingPlatform.Domain.Entities;

/// <summary>
/// Core aggregate for a coach/consultant tenant.
/// Every coach owns a subdomain and is a Stripe Connect account.
/// TenantId == Coach.Id — the coach IS the tenant root.
/// </summary>
public sealed class Coach : AggregateRoot, IAuditable, ISoftDeletable
{
    // ── Identity ──
    public Slug Subdomain { get; private set; } = null!;
    public Email Email { get; private set; } = null!;
    public string DisplayName { get; private set; } = null!;
    public string? Bio { get; private set; }
    public string? AvatarUrl { get; private set; }

    // ── Tenant ──
    /// <summary>TenantId is the coach's own Id — used by EF global query filters.</summary>
    public TenantId TenantId => new(Id);

    // ── Stripe ──
    public string? StripeAccountId { get; private set; }
    public bool StripeOnboarded => StripeAccountId is not null;

    // ── Status ──
    public CoachStatus Status { get; private set; }
    public SubscriptionPlan Plan { get; private set; }

    // ── Soft Delete ──
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAtUtc { get; private set; }
    public void MarkAsDeleted() { IsDeleted = true; DeletedAtUtc = DateTime.UtcNow; }

    private Coach() { }

    /// <summary>Factory method — the only way to create a Coach.</summary>
    public static Coach Register(Slug subdomain, Email email, string displayName)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("Display name is required.", nameof(displayName));

        var coach = new Coach
        {
            Subdomain = subdomain,
            Email = email,
            DisplayName = displayName,
            Status = CoachStatus.Pending,
            Plan = SubscriptionPlan.Starter
        };

        coach.RaiseDomainEvent(new CoachRegisteredEvent(coach.Id, subdomain.Value, email.Value));
        return coach;
    }

    /// <summary>Called when Stripe Connect onboarding webhook fires.</summary>
    public void CompleteStripeOnboarding(string stripeAccountId)
    {
        if (string.IsNullOrWhiteSpace(stripeAccountId))
            throw new ArgumentException("Stripe account ID is required.", nameof(stripeAccountId));

        if (Status != CoachStatus.Pending)
            throw new InvalidCoachStateException("complete Stripe onboarding", Status.ToString());

        StripeAccountId = stripeAccountId;
        Status = CoachStatus.Active;
        RaiseDomainEvent(new CoachStripeOnboardedEvent(Id, stripeAccountId));
    }

    /// <summary>Update public profile details.</summary>
    public void UpdateProfile(string displayName, string? bio, string? avatarUrl)
    {
        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("Display name is required.", nameof(displayName));

        DisplayName = displayName;
        Bio = bio;
        AvatarUrl = avatarUrl;
    }

    public void Suspend() => Status = CoachStatus.Suspended;
    public void Reactivate()
    {
        if (Status != CoachStatus.Suspended)
            throw new InvalidCoachStateException("reactivate", Status.ToString());
        Status = CoachStatus.Active;
    }

    public void Upgrade(SubscriptionPlan plan) => Plan = plan;
}
