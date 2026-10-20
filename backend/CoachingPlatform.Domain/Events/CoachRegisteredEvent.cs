using CoachingPlatform.Domain.Common;

namespace CoachingPlatform.Domain.Events;

public sealed record CoachRegisteredEvent(
    Guid CoachId,
    string Subdomain,
    string Email,
    DateTime OccurredOn) : IDomainEvent
{
    public CoachRegisteredEvent(Guid coachId, string subdomain, string email)
        : this(coachId, subdomain, email, DateTime.UtcNow) { }
}
