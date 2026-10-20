using CoachingPlatform.Application.Common;
using CoachingPlatform.Application.Interfaces;
using CoachingPlatform.Domain.Entities;
using CoachingPlatform.Domain.ValueObjects;
using MediatR;

namespace CoachingPlatform.Application.Features.Coaches.RegisterCoach;

internal sealed class RegisterCoachCommandHandler(
    ICoachRepository coachRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RegisterCoachCommand, Result<RegisterCoachResponse>>
{
    public async Task<Result<RegisterCoachResponse>> Handle(
        RegisterCoachCommand request,
        CancellationToken cancellationToken)
    {
        var slug = new Slug(request.Subdomain);
        var email = new Email(request.Email);

        // Enforce subdomain uniqueness
        var existing = await coachRepository.GetBySlugAsync(slug, cancellationToken);
        if (existing is not null)
            return Result<RegisterCoachResponse>.Failure($"Subdomain '{slug}' is already taken.");

        // Enforce email uniqueness
        var byEmail = await coachRepository.GetByEmailAsync(email, cancellationToken);
        if (byEmail is not null)
            return Result<RegisterCoachResponse>.Failure("An account with this email already exists.");

        var coach = Coach.Register(slug, email, request.DisplayName);
        await coachRepository.AddAsync(coach, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<RegisterCoachResponse>.Success(new RegisterCoachResponse(coach.Id, slug.Value));
    }
}
