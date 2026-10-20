using System.Security.Claims;
using CoachingPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace CoachingPlatform.Infrastructure.Services;

/// <summary>
/// Reads the authenticated user from the current Clerk JWT.
/// Clerk issues "sub" as the user id, and "email" as the email claim.
/// </summary>
internal sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor)
    : ICurrentUserService
{
    private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

    public string? UserId =>
        User?.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User?.FindFirstValue("sub");

    public string? UserName =>
        User?.FindFirstValue(ClaimTypes.Name)
        ?? User?.FindFirstValue("name");

    public string? Email =>
        User?.FindFirstValue(ClaimTypes.Email)
        ?? User?.FindFirstValue("email");

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;
}
