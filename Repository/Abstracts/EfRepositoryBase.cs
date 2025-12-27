using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Models.Entities.Base;

namespace Repository.Abstracts;

public class EfRepositoryBase<TEntity, TContext> : IAsyncRepository<TEntity>, IQuery<TEntity>
    where TContext : DbContext
    where TEntity : BaseEntity

{
    protected readonly TContext Context;

    public EfRepositoryBase(TContext context)
    {
        Context = context;
    }


    public IQueryable<TEntity> Query() => Context.Set<TEntity>();

    public Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellation = default)
    {
        entity.CreatedAt = DateTime.UtcNow;
        Context.Entry(entity).State = EntityState.Added;

        return Task.FromResult(entity);
    }

    public Task<TEntity> UpdateAsync(TEntity entity, CancellationToken cancellation = default)
    {
        entity.UpdatedAt = DateTime.UtcNow;

        Context.Entry(entity).State = EntityState.Modified;

        return Task.FromResult(entity);
    }

    public async Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities,
        CancellationToken cancellationToken = default)
    {
        foreach (var entity in entities)
            entity.CreatedAt = DateTime.UtcNow;


        await Context.AddRangeAsync(entities, cancellationToken);

        return entities;
    }

    public Task<ICollection<TEntity>> DeleteRangeAsync(ICollection<TEntity> entities,
        CancellationToken cancellationToken = default)
    {
        Context.RemoveRange(entities);
        return Task.FromResult(entities);
    }

    public Task<TEntity> DeleteAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        Context.Remove(entity);
        return Task.FromResult(entity);
    }

    public Task<IEnumerable<TEntity>> UpdateRangeAsync(IEnumerable<TEntity> entities,
        CancellationToken cancellationToken = default)
    {
        foreach (var entity in entities)
            entity.UpdatedAt = DateTime.UtcNow;

        Context.UpdateRange(entities);

        return Task.FromResult(entities);
    }

    public async Task<TEntity?> GetByIdAsync(int id, Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null,
        bool enableTracking = true,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> queryable = Query();

        if (!enableTracking)
        {
            queryable = queryable.AsNoTrackingWithIdentityResolution();
        }

        if (include is not null)
        {
            queryable = include(queryable);
        }

        return await queryable.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null, bool enableTracking = true,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> queryable = Query();

        if (!enableTracking)
        {
            queryable = queryable.AsNoTrackingWithIdentityResolution();
        }

        if (include is not null)
        {
            queryable = include(queryable);
        }

        if (predicate is not null)
            queryable = queryable.Where(predicate);


        if (orderBy is not null)
            return await orderBy(queryable).ToListAsync(cancellationToken);

        return await queryable.ToListAsync(cancellationToken);
    }

    public async Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> predicate,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null, bool enableTracking = true,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> queryable = Query();

        if (!enableTracking)
        {
            queryable = queryable.AsNoTrackingWithIdentityResolution();
        }

        if (include is not null)
        {
            queryable = include(queryable);
        }


        return await queryable.FirstOrDefaultAsync(predicate, cancellationToken);
    }

    public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>>? predicate = null, bool enableTracking = true,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> queryable = Query();

        if (!enableTracking)
        {
            queryable = queryable.AsNoTrackingWithIdentityResolution();
        }

        if (predicate is not null)
            queryable = queryable.Where(predicate);


        return await queryable.AnyAsync(cancellationToken);
    }

    public Task<TEntity> SoftDeleteAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        Context.Entry(entity).State = EntityState.Modified;
        return Task.FromResult(entity);
    }
}