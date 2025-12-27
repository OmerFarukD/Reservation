using System.Diagnostics.Contracts;
using System.Linq.Expressions;
using Models.Entities.Base;

namespace Repository.Abstracts;

public interface IAsyncRepository<TEntity> : IQuery<TEntity>
    where TEntity : BaseEntity
{
    Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellation = default);
    Task<TEntity> UpdateAsync(TEntity entity, CancellationToken cancellation = default);

    Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities,
        CancellationToken cancellationToken = default);

    Task<ICollection<TEntity>> DeleteRangeAsync(ICollection<TEntity> entities,
        CancellationToken cancellationToken = default);

    Task<TEntity> DeleteAsync(TEntity entity, CancellationToken cancellationToken = default);

    Task<IEnumerable<TEntity>> UpdateRangeAsync(IEnumerable<TEntity> entities,
        CancellationToken cancellationToken = default);


    Task<TEntity?> GetByIdAsync(
        int id,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null,
        bool enableTracking = true,
        CancellationToken cancellationToken = default);


    Task<List<TEntity>> GetListAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null,
        bool enableTracking = true,
        CancellationToken cancellationToken = default);


    Task<TEntity?> GetAsync(
        Expression<Func<TEntity, bool>> predicate,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null,
        bool enableTracking = true,
        CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        bool enableTracking = true,
        CancellationToken cancellationToken = default);

    Task<TEntity> SoftDeleteAsync(TEntity entity, CancellationToken cancellationToken = default);
}