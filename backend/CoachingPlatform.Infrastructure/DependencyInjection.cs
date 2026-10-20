using CoachingPlatform.Application.Interfaces;
using CoachingPlatform.Infrastructure.Persistence;
using CoachingPlatform.Infrastructure.Persistence.Interceptors;
using CoachingPlatform.Infrastructure.Persistence.Repositories;
using CoachingPlatform.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace CoachingPlatform.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddPersistence(configuration)
            .AddClerkAuthentication(configuration)
            .AddApplicationServices()
            .AddOutboxProcessing();

        return services;
    }

    // ── Persistence ────────────────────────────────────────────────────────
    private static IServiceCollection AddPersistence(
        this IServiceCollection services, IConfiguration configuration)
    {
        // EF Interceptors (Scoped — one per DbContext lifetime)
        // Ordering: SoftDelete → Auditable → SlowQuery
        services.AddScoped<SoftDeleteInterceptor>();
        services.AddScoped<AuditableEntityInterceptor>();
        services.AddSingleton<SlowQueryInterceptor>();

        services.AddDbContext<CoachingPlatformDbContext>((sp, opts) =>
        {
            opts.UseNpgsql(
                    configuration.GetConnectionString("Postgres"),
                    npgsql => npgsql.MigrationsAssembly(
                        typeof(CoachingPlatformDbContext).Assembly.GetName().Name))
                .AddInterceptors(
                    sp.GetRequiredService<SoftDeleteInterceptor>(),
                    sp.GetRequiredService<AuditableEntityInterceptor>(),
                    sp.GetRequiredService<SlowQueryInterceptor>());
        });

        // Repositories
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<ICoachRepository, CoachRepository>();
        services.AddScoped<IClientRepository, ClientRepository>();

        // Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }

    // ── Clerk JWT authentication ────────────────────────────────────────────
    private static IServiceCollection AddClerkAuthentication(
        this IServiceCollection services, IConfiguration configuration)
    {
        var clerkSection = configuration.GetSection("Clerk");
        var authority = clerkSection["Authority"]
            ?? throw new InvalidOperationException("Clerk:Authority is required.");
        var audience = clerkSection["Audience"] ?? "coaching-platform";

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opts =>
            {
                opts.Authority = authority;
                opts.Audience = audience;
                opts.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ClockSkew = TimeSpan.FromMinutes(5)
                };

                // Allow JWT in the "Authorization: Bearer <token>" header
                opts.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = ctx =>
                    {
                        ctx.HttpContext.Items["AuthenticationError"] = ctx.Exception.Message;
                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorization();

        return services;
    }

    // ── Application services ───────────────────────────────────────────────
    private static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<ITenantContext, HttpContextTenantContext>();

        return services;
    }

    // ── Outbox background processing ───────────────────────────────────────
    private static IServiceCollection AddOutboxProcessing(
        this IServiceCollection services)
    {
        services.AddScoped<OutboxBatchProcessor>();
        services.AddHostedService<OutboxProcessor>();

        return services;
    }
}
