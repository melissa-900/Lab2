using Lab1Api.Entities;

namespace Lab1Api.Repositories.Contracts;

public interface ITagRepository : IGenericRepository<Tag, int>
{
    Task<bool> ExistsAsync(int id);
    Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
    Task<List<Tag>> FindByIdsAsync(IEnumerable<int> ids);
}