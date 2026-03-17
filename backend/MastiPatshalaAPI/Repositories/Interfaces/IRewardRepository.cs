using MastiPatshalaAPI.Models;

namespace MastiPatshalaAPI.Repositories.Interfaces;

public interface IRewardRepository
{
    Task<Reward?> GetByIdAsync(Guid id);
    Task<IEnumerable<Reward>> GetAllAsync();
    Task<IEnumerable<Reward>> GetByChildIdAsync(Guid childId);
    Task GrantToChildAsync(Guid childId, Guid rewardId);
    Task AddAsync(Reward entity);
    void Update(Reward entity);
    void Remove(Reward entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

