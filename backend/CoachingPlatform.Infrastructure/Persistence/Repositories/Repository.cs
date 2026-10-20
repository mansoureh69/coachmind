using CoachingPlatform.Application.Interfaces;
using CoachingPlatform.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace CoachingPlatform.Infrastructure.Persistence.Repositories;

internal class Repository<T>(CoachingPlatformDbContext context) : IRepository<T>
    where T : AggregateRoot
{
    protected readonly DbSet<T> DbSet = context.Set<T>();

    public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await DbSet.FindAsync([id], cancellationToken);

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
        => await DbSet.ToListAsync(cancellationToken);

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
        => await DbSet.AddAsync(entity, cancellationToken);

    public void Update(T entity)
        => DbSet.Update(entity);

    public void Remove(T entity)
        => DbSet.Remove(entity);   // SoftDeleteInterceptor converts this to UPDATE
}
