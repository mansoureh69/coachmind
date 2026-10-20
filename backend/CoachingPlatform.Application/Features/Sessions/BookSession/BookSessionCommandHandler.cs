using CoachingPlatform.Application.Common;
using CoachingPlatform.Application.Interfaces;
using CoachingPlatform.Domain.Entities;
using CoachingPlatform.Domain.ValueObjects;
using MediatR;

namespace CoachingPlatform.Application.Features.Sessions.BookSession;

internal sealed class BookSessionCommandHandler(
    ICoachRepository coachRepository,
    IUnitOfWork unitOfWork,
    ITenantContext tenantContext,
    IRepository<CoachingSession> sessionRepository)
    : IRequestHandler<BookSessionCommand, Result<BookSessionResponse>>
{
    public async Task<Result<BookSessionResponse>> Handle(
        BookSessionCommand request,
        CancellationToken cancellationToken)
    {
        var tenantId = tenantContext.Current;
        var coach = await coachRepository.GetByIdAsync(tenantId.Value, cancellationToken);
        if (coach is null)
            return Result<BookSessionResponse>.Failure("Coach not found.");

        Money? price = request.PriceAmount.HasValue
            ? new Money(request.PriceAmount.Value, request.Currency ?? "USD")
            : null;

        var session = CoachingSession.Book(
            tenantId,
            tenantId.Value,
            request.ClientId,
            request.ScheduledAt,
            request.DurationMinutes,
            price);

        await sessionRepository.AddAsync(session, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<BookSessionResponse>.Success(new BookSessionResponse(session.Id, session.ScheduledAt));
    }
}
