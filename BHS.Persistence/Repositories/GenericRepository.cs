using System.Linq.Expressions;
using BHS.Application.Interfaces.Repositories;
using BHS.Domain.Entities;
using BHS.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace BHS.Persistence.Repositories;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
{
    protected readonly DbSet<TEntity> _dbSet;

    protected GenericRepository(ApplicationDbContext context)
    {
        _dbSet = context.Set<TEntity>();
    }
    
    public virtual async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken) 
        => await _dbSet.FindAsync(id, cancellationToken);
    
    public virtual async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken)
        => await _dbSet.ToListAsync(cancellationToken);
    
    public virtual async Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken)
        => await _dbSet.Where(predicate).ToListAsync(cancellationToken);

    public virtual async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken)
        => (await _dbSet.AddAsync(entity, cancellationToken)).Entity;
    
    public virtual async Task<IEnumerable<TEntity>> AddRangeAsync(IList<TEntity> entities, CancellationToken cancellationToken)
    {
        await _dbSet.AddRangeAsync(entities, cancellationToken);
        return entities;
    }
    
    public virtual Task UpdateAsync(TEntity entity, CancellationToken cancellationToken)
    {
        _dbSet.Update(entity);
        return Task.FromResult(entity);
    }
    
    public virtual async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        if (entity != null)
        {
            _dbSet.Remove(entity);
        }
    }
    
    public virtual async Task<int> CountAsync(CancellationToken cancellationToken)
        => await _dbSet.CountAsync(cancellationToken);
    
    public virtual async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken)
        => await _dbSet.AnyAsync(e => e.Id == id, cancellationToken);
}