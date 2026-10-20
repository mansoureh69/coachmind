using CoachingPlatform.Application.Common;
using MediatR;

namespace CoachingPlatform.Application.Features.Coaches.RegisterCoach;

public record RegisterCoachCommand(
    string Email,
    string Subdomain,
    string DisplayName) : IRequest<Result<RegisterCoachResponse>>;

public record RegisterCoachResponse(Guid CoachId, string Subdomain);
