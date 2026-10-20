using CoachingPlatform.Domain.Common;

namespace CoachingPlatform.Domain.Events;

public sealed record SessionCancelledEvent(
    Guid SessionId,
    Guid CoachId,
    Guid ClientId,
    string Reason,
    DateTime OccurredOn) : IDomainEvent
{
    public SessionCancelledEvent(Guid sessionId, Guid coachId, Guid clientId, string reason)
        : this(sessionId, coachId, clientId, reason, DateTime.UtcNow) { }
}
