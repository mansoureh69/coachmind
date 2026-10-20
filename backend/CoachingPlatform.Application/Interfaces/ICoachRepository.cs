using CoachingPlatform.Application.Interfaces;
using CoachingPlatform.Domain.Entities;
using CoachingPlatform.Domain.ValueObjects;

namespace CoachingPlatform.Application.Interfaces;

public interface ICoachRepository : IRepository<Coach>
{
    Task<Coach?> GetBySlugAsync(Slug slug, CancellationToken cancellationToken = default);
    Task<Coach?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default);
}
