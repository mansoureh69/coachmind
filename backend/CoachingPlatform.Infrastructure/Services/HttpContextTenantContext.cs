using CoachingPlatform.Application.Interfaces;
using CoachingPlatform.Domain.ValueObjects;
using Microsoft.AspNetCore.Http;

namespace CoachingPlatform.Infrastructure.Services;

/// <summary>
/// Reads the TenantId placed by SubdomainTenantMiddleware into HttpContext.Items.
/// Scoped lifetime — one per HTTP request.
/// </summary>
internal sealed class HttpContextTenantContext(IHttpContextAccessor httpContextAccessor) : ITenantContext
{
    private const string TenantIdKey = "TenantId";

    public TenantId Current
    {
        get
        {
            var ctx = httpContextAccessor.HttpContext
                ?? throw new InvalidOperationException("No active HTTP context.");

            if (ctx.Items.TryGetValue(TenantIdKey, out var value) && value is Guid tenantGuid)
                return new TenantId(tenantGuid);

            throw new InvalidOperationException(
                "TenantId has not been resolved for this request. " +
                "Ensure SubdomainTenantMiddleware runs before the controller.");
        }
    }

    public bool IsResolved =>
        httpContextAccessor.HttpContext?.Items.ContainsKey(TenantIdKey) == true;
}
