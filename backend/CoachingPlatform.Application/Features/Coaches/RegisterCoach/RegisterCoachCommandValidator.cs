using FluentValidation;

namespace CoachingPlatform.Application.Features.Coaches.RegisterCoach;

public sealed class RegisterCoachCommandValidator : AbstractValidator<RegisterCoachCommand>
{
    public RegisterCoachCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email is required.");

        RuleFor(x => x.Subdomain)
            .NotEmpty().WithMessage("Subdomain is required.")
            .Matches(@"^[a-z0-9][a-z0-9-]{1,61}[a-z0-9]$")
            .WithMessage("Subdomain must be 3-63 characters: lowercase letters, digits and hyphens only.");

        RuleFor(x => x.DisplayName)
            .NotEmpty().WithMessage("Display name is required.")
            .MaximumLength(100).WithMessage("Display name must not exceed 100 characters.");
    }
}
