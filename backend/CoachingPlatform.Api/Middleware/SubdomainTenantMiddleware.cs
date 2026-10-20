using CoachingPlatform.Domain.ValueObjects;
using CoachingPlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CoachingPlatform.Api.Middleware;

/// <summary>
/// Resolves the TenantId from the subdomain of the incoming request host.
///
/// Pattern: {subdomain}.platform.com → look up Coach by subdomain → store TenantId in Items.
///
/// For local development, the X-Tenant-Subdomain header overrides the host.
/// </summary>
public sealed class SubdomainTenantMiddleware(RequestDelegate next, ILogger<SubdomainTenantMiddleware> logger)
{
    private const string TenantIdKey = "TenantId";

    public async Task InvokeAsync(HttpContext context, CoachingPlatformDbContext dbContext)
    {
        // Allow dev override via header
        var subdomain = context.Request.Headers["X-Tenant-Subdomain"].FirstOrDefault()
                        ?? ExtractSubdomain(context.Request.Host.Host);

        if (string.IsNullOrWhiteSpace(subdomain))
        {
            // No subdomain — skip (health checks, swagger, etc.)
            await next(context);
            return;
        }

        var coach = await dbContext.Coaches
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Subdomain.Value == subdomain);

        if (coach is null)
        {
            logger.LogWarning("Tenant not found for subdomain: {Subdomain}", subdomain);
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsJsonAsync(new { error = $"Tenant '{subdomain}' not found." });
            return;
        }

        context.Items[TenantIdKey] = coach.Id;
        await next(context);
    }

    private static string? ExtractSubdomain(string host)
    {
        // host = "acme.platform.com" → "acme"
        // host = "localhost" → null (local dev without header)
        var parts = host.Split('.');
        return parts.Length >= 3 ? parts[0] : null;
    }
}
