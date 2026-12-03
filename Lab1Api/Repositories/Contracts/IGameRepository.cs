using Lab1Api.Entities;

namespace Lab1Api.Repositories.Contracts;

public interface IGameRepository : IGenericRepository<Game, int>
{
    Task<List<Game>> GetAllWithDetailsAsync();
    Task<Game?> FindByIdWithDetailsAsync(int id);
    Task<List<Game>> GetByStudioIdAsync(int studioId);
    Task<List<Game>> GetByTagIdAsync(int tagId);
}