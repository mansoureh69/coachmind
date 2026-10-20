namespace CoachingPlatform.Application.Interfaces;

public record CalendarEvent(string EventId, string HtmlLink);

public interface ICalendarService
{
    Task<CalendarEvent> CreateEventAsync(
        string coachCalendarId,
        string title,
        DateTime startUtc,
        DateTime endUtc,
        string? attendeeEmail = null,
        string? meetingUrl = null,
        CancellationToken ct = default);

    Task UpdateEventAsync(string calendarId, string eventId, DateTime startUtc, DateTime endUtc, CancellationToken ct = default);
    Task DeleteEventAsync(string calendarId, string eventId, CancellationToken ct = default);
}
