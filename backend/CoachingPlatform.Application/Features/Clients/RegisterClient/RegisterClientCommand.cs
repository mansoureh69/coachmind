using CoachingPlatform.Application.Common;
using MediatR;

namespace CoachingPlatform.Application.Features.Clients.RegisterClient;

public record RegisterClientCommand(
    string Email,
    string FullName,
    string? ClerkUserId = null) : IRequest<Result<RegisterClientResponse>>;

public record RegisterClientResponse(Guid ClientId, string Email);
