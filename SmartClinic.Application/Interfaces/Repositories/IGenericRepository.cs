using System.Linq.Expressions;

namespace SmartClinic.Application.Interfaces.Repositories;

public interface IGenericRepository<TEntity, TKey> where TEntity : class
{
    Task<List<TEntity>> GetAllAsync(
        Expression<Func<TEntity, bool>>? filter = null,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null
    );

    Task<TEntity?> GetByIdAsync(TKey id);
    Task AddAsync(TEntity entity);
    void Update(TEntity entity);
    void Delete(TEntity entity);
    Task<IQueryable<TEntity>> QueryAsync();

    Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> predicate);
}