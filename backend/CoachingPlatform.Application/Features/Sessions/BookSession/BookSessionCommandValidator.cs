using FluentValidation;

namespace CoachingPlatform.Application.Features.Sessions.BookSession;

public sealed class BookSessionCommandValidator : AbstractValidator<BookSessionCommand>
{
    public BookSessionCommandValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();
        RuleFor(x => x.ScheduledAt).GreaterThan(DateTime.UtcNow).WithMessage("Session must be in the future.");
        RuleFor(x => x.DurationMinutes).GreaterThan(0).LessThanOrEqualTo(480);
    }
}
