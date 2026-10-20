using CoachingPlatform.Application.Interfaces;
using CoachingPlatform.Domain.Entities;
using CoachingPlatform.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CoachingPlatform.Infrastructure.Persistence.Repositories;

internal sealed class CoachRepository(CoachingPlatformDbContext context)
    : Repository<Coach>(context), ICoachRepository
{
    public async Task<Coach?> GetBySlugAsync(Slug subdomain, CancellationToken ct = default)
        => await DbSet.FirstOrDefaultAsync(c => c.Subdomain.Value == subdomain.Value, ct);

    public async Task<Coach?> GetByEmailAsync(Email email, CancellationToken ct = default)
        => await DbSet.FirstOrDefaultAsync(c => c.Email.Value == email.Value, ct);
}
