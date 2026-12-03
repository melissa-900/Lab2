using Lab1Api.Data;
using Lab1Api.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Lab1Api.Repositories;

internal class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey>
    where TEntity : class
{
    protected readonly AppDbContext _context;

    public GenericRepository(AppDbContext context)
    {
        _context = context;
    }

    public virtual Task<List<TEntity>> GetAllAsync() =>
        _context.Set<TEntity>().AsNoTracking().ToListAsync();

    public virtual Task<TEntity?> FindByIdAsync(TKey key) =>
        _context.Set<TEntity>().FindAsync(key).AsTask();

    public virtual async Task AddAsync(TEntity entity)
    {
        _context.Set<TEntity>().Add(entity);
        await _context.SaveChangesAsync();
    }

    public virtual async Task UpdateAsync(TEntity entity)
    {
        if (_context.Entry(entity).State == EntityState.Detached)
            _context.Set<TEntity>().Update(entity);

        await _context.SaveChangesAsync();
    }

    public virtual async Task DeleteAsync(TEntity entity)
    {
        _context.Set<TEntity>().Remove(entity);
        await _context.SaveChangesAsync();
    }

    public virtual Task DeleteAllAsync() =>
        _context.Set<TEntity>().ExecuteDeleteAsync();
}