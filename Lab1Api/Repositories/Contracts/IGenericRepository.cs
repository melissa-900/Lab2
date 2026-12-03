namespace Lab1Api.Repositories.Contracts;

public interface IGenericRepository<TEntity, TKey> where TEntity : class
{
    Task<List<TEntity>> GetAllAsync();
    Task<TEntity?> FindByIdAsync(TKey key);
    Task AddAsync(TEntity entity);
    Task UpdateAsync(TEntity entity);
    Task DeleteAsync(TEntity entity);
    Task DeleteAllAsync();
}