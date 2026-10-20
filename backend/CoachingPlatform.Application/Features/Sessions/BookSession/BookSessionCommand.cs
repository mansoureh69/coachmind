using CoachingPlatform.Application.Common;
using MediatR;

namespace CoachingPlatform.Application.Features.Sessions.BookSession;

public record BookSessionCommand(
    Guid ClientId,
    DateTime ScheduledAt,
    int DurationMinutes,
    decimal? PriceAmount = null,
    string? Currency = null) : IRequest<Result<BookSessionResponse>>;

public record BookSessionResponse(Guid SessionId, DateTime ScheduledAt);
