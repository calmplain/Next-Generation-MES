using System.Linq.Expressions;
using HumesMES.Domain.Common;
using HumesMES.Domain.Repositories;
using HumesMES.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HumesMES.Infrastructure.Repositories;

/// <summary>泛型仓储基类实现 —— 基于 SystemDbContext</summary>
public class Repository<T>(SystemDbContext db) : IRepository<T> where T : BaseEntity
{
    protected readonly DbSet<T> Set = db.Set<T>();

    public IQueryable<T> Query() => Set.AsQueryable();

    public async Task<T?> GetByIdAsync(long id, CancellationToken ct = default)
        => await Set.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        => await Set.AnyAsync(predicate, ct);

    public async Task<(IReadOnlyList<T> Items, int Total)> GetPagedAsync(
        IQueryable<T> query, int page, int pageSize, CancellationToken ct = default)
    {
        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
        return (items, total);
    }

    public async Task AddAsync(T entity, CancellationToken ct = default)
        => await Set.AddAsync(entity, ct);

    public Task UpdateAsync(T entity, CancellationToken ct = default)
    {
        db.Entry(entity).State = EntityState.Modified;
        return Task.CompletedTask;
    }

    public Task SoftDeleteAsync(T entity, CancellationToken ct = default)
    {
        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        db.Entry(entity).State = EntityState.Modified;
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await db.SaveChangesAsync(ct);
}
