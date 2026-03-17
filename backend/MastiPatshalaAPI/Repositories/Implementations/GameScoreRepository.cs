using Microsoft.EntityFrameworkCore;
using MastiPatshalaAPI.Data;
using MastiPatshalaAPI.Models;
using MastiPatshalaAPI.Repositories.Interfaces;

namespace MastiPatshalaAPI.Repositories.Implementations;

public class GameScoreRepository : IGameScoreRepository
{
    private readonly MastiPatshalaDbContext _context;
    private readonly DbSet<GameScore> _dbSet;

    public GameScoreRepository(MastiPatshalaDbContext context)
    {
        _context = context;
        _dbSet = context.Set<GameScore>();
    }

    public async Task<GameScore?> GetByIdAsync(Guid id) =>
        await _dbSet.FirstOrDefaultAsync(gs => gs.Id == id);

    public async Task<IEnumerable<GameScore>> GetAllAsync() =>
        await _dbSet.ToListAsync();

    public async Task<IEnumerable<GameScore>> GetByChildIdAsync(Guid childId) =>
        await _dbSet.Where(gs => gs.ChildId == childId).ToListAsync();

    public async Task<IEnumerable<GameScore>> GetTopScoresAsync(string gameName, int top = 10) =>
        await _dbSet.Where(gs => gs.GameName == gameName).OrderByDescending(gs => gs.Score).Take(top).ToListAsync();

    public async Task AddAsync(GameScore entity) =>
        await _dbSet.AddAsync(entity);

    public void Update(GameScore entity) =>
        _dbSet.Update(entity);

    public void Remove(GameScore entity) =>
        _dbSet.Remove(entity);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);
}

