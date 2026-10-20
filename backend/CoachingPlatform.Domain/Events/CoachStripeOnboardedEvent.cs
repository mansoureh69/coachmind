using CoachingPlatform.Domain.Common;

namespace CoachingPlatform.Domain.Events;

public sealed record CoachStripeOnboardedEvent(
    Guid CoachId,
    string StripeAccountId,
    DateTime OccurredOn) : IDomainEvent
{
    public CoachStripeOnboardedEvent(Guid coachId, string stripeAccountId)
        : this(coachId, stripeAccountId, DateTime.UtcNow) { }
}
