using Lab1Api.Data;
using Lab1Api.Entities;
using Lab1Api.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Lab1Api.Repositories;

internal class GameRepository : GenericRepository<Game, int>, IGameRepository
{
    public GameRepository(AppDbContext context) : base(context)
    {
    }

    public Task<List<Game>> GetAllWithDetailsAsync() =>
        _context.Games
            .AsNoTracking()
            .Include(g => g.Studios)
            .Include(g => g.Tags)
            .ToListAsync();

    public Task<Game?> FindByIdWithDetailsAsync(int id) =>
        _context.Games
            .Include(g => g.Studios)
            .Include(g => g.Tags)
            .FirstOrDefaultAsync(g => g.Id == id);

    public Task<List<Game>> GetByStudioIdAsync(int studioId) =>
        _context.Games
            .AsNoTracking()
            .Include(g => g.Studios)
            .Include(g => g.Tags)
            .Where(g => g.Studios.Any(s => s.Id == studioId))
            .ToListAsync();

    public Task<List<Game>> GetByTagIdAsync(int tagId) =>
        _context.Games
            .AsNoTracking()
            .Include(g => g.Studios)
            .Include(g => g.Tags)
            .Where(g => g.Tags.Any(t => t.Id == tagId))
            .ToListAsync();
}