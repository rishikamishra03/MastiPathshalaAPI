using MastiPatshalaAPI.Models;

namespace MastiPatshalaAPI.Repositories.Interfaces;

public interface IGameScoreRepository
{
    Task<GameScore?> GetByIdAsync(Guid id);
    Task<IEnumerable<GameScore>> GetAllAsync();
    Task<IEnumerable<GameScore>> GetByChildIdAsync(Guid childId);
    Task<IEnumerable<GameScore>> GetTopScoresAsync(string gameName, int top = 10);
    Task AddAsync(GameScore entity);
    void Update(GameScore entity);
    void Remove(GameScore entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

