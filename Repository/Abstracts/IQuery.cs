using Models.Entities.Base;

namespace Repository.Abstracts;

public interface IQuery<TEntity> where TEntity : BaseEntity
{
    IQueryable<TEntity> Query();
}