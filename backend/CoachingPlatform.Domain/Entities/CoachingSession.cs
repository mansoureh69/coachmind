using CoachingPlatform.Domain.Common;
using CoachingPlatform.Domain.Enums;
using CoachingPlatform.Domain.Events;
using CoachingPlatform.Domain.Exceptions;
using CoachingPlatform.Domain.ValueObjects;

namespace CoachingPlatform.Domain.Entities;

/// <summary>
/// A 1:1 coaching session between a coach and a client.
/// Scoped to a TenantId (= coach's Id) for multi-tenant isolation.
/// </summary>
public sealed class CoachingSession : AggregateRoot, IAuditable
{
    public TenantId TenantId { get; private set; } = null!;
    public Guid CoachId { get; private set; }
    public Guid ClientId { get; private set; }
    public DateTime ScheduledAt { get; private set; }
    public int DurationMinutes { get; private set; }
    public SessionStatus Status { get; private set; }
    public string? MeetingUrl { get; private set; }
    public string? Notes { get; private set; }
    public Money? Price { get; private set; }
    public string? GoogleCalendarEventId { get; private set; }

    private CoachingSession() { }

    public static CoachingSession Book(
        TenantId tenantId,
        Guid coachId,
        Guid clientId,
        DateTime scheduledAt,
        int durationMinutes,
        Money? price = null)
    {
        if (scheduledAt < DateTime.UtcNow)
            throw new ArgumentException("Session must be scheduled in the future.", nameof(scheduledAt));
        if (durationMinutes <= 0)
            throw new ArgumentException("Duration must be positive.", nameof(durationMinutes));

        var session = new CoachingSession
        {
            TenantId = tenantId,
            CoachId = coachId,
            ClientId = clientId,
            ScheduledAt = scheduledAt,
            DurationMinutes = durationMinutes,
            Status = SessionStatus.Scheduled,
            Price = price
        };

        session.RaiseDomainEvent(new SessionBookedEvent(session.Id, coachId, clientId, scheduledAt));
        return session;
    }

    public void SetMeetingUrl(string meetingUrl) => MeetingUrl = meetingUrl;
    public void SetCalendarEventId(string eventId) => GoogleCalendarEventId = eventId;

    public void Start()
    {
        EnsureStatus(SessionStatus.Scheduled, "start");
        Status = SessionStatus.InProgress;
    }

    public void Complete(string? notes = null)
    {
        EnsureStatus(SessionStatus.InProgress, "complete");
        Status = SessionStatus.Completed;
        Notes = notes;
    }

    public void Cancel(string reason)
    {
        if (Status is SessionStatus.Completed or SessionStatus.Cancelled)
            throw new InvalidSessionStateException("cancel", Status.ToString());
        Status = SessionStatus.Cancelled;
        RaiseDomainEvent(new SessionCancelledEvent(Id, CoachId, ClientId, reason));
    }

    public void MarkNoShow()
    {
        EnsureStatus(SessionStatus.Scheduled, "mark no-show");
        Status = SessionStatus.NoShow;
    }

    private void EnsureStatus(SessionStatus expected, string action)
    {
        if (Status != expected)
            throw new InvalidSessionStateException(action, Status.ToString());
    }
}
