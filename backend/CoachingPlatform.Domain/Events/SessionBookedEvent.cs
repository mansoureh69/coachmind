using CoachingPlatform.Domain.Common;

namespace CoachingPlatform.Domain.Events;

public sealed record SessionBookedEvent(
    Guid SessionId,
    Guid CoachId,
    Guid ClientId,
    DateTime ScheduledAt,
    DateTime OccurredOn) : IDomainEvent
{
    public SessionBookedEvent(Guid sessionId, Guid coachId, Guid clientId, DateTime scheduledAt)
        : this(sessionId, coachId, clientId, scheduledAt, DateTime.UtcNow) { }
}
