using Microsoft.EntityFrameworkCore;
using SmartClinic.Application.Interfaces.Repositories;
using SmartClinic.Infrastructure.Data;
using System.Linq.Expressions;

namespace SmartClinic.Infrastructure.Repositories.Base;

public class BaseRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey>
    where TEntity : class
{
    protected readonly AppDbContext _db;
    protected readonly DbSet<TEntity> _dbSet;

    public BaseRepository(AppDbContext db)
    {
        _db = db;
        _dbSet = _db.Set<TEntity>();
    }

    public async Task<List<TEntity>> GetAllAsync(
        Expression<Func<TEntity, bool>>? filter = null,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include = null)
    {
        IQueryable<TEntity> query = _dbSet;

        if (filter != null) query = query.Where(filter);
        if (include != null) query = include(query);

        return await query.ToListAsync();
    }

    public async Task<TEntity?> GetByIdAsync(TKey id)
        => await _dbSet.FindAsync(id);

    public async Task AddAsync(TEntity entity)
        => await _dbSet.AddAsync(entity);

    public void Update(TEntity entity)
        => _dbSet.Update(entity);

    public void Delete(TEntity entity)
        => _dbSet.Remove(entity);

    public Task<IQueryable<TEntity>> QueryAsync()
        => Task.FromResult(_dbSet.AsQueryable());

    public async Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> predicate)
        => await _dbSet.FirstOrDefaultAsync(predicate);
    

}