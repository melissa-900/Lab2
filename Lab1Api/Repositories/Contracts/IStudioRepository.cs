using Lab1Api.Entities;

namespace Lab1Api.Repositories.Contracts;

public interface IStudioRepository : IGenericRepository<Studio, int>
{
    Task<bool> ExistsAsync(int id);
    Task<List<Studio>> FindByIdsAsync(IEnumerable<int> ids);
}