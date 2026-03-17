using Microsoft.EntityFrameworkCore;
using MastiPatshalaAPI.Data;
using MastiPatshalaAPI.Models;
using MastiPatshalaAPI.Repositories.Interfaces;

namespace MastiPatshalaAPI.Repositories.Implementations;

public class RewardRepository : IRewardRepository
{
    private readonly MastiPatshalaDbContext _context;
    private readonly DbSet<Reward> _dbSet;

    public RewardRepository(MastiPatshalaDbContext context)
    {
        _context = context;
        _dbSet = context.Set<Reward>();
    }

    public async Task<Reward?> GetByIdAsync(Guid id) =>
        await _dbSet.FirstOrDefaultAsync(r => r.Id == id);

    public async Task<IEnumerable<Reward>> GetAllAsync() =>
        await _dbSet.ToListAsync();

    public async Task<IEnumerable<Reward>> GetByChildIdAsync(Guid childId)
    {
        // No child-reward relation defined in the current model. Return empty list as a placeholder.
        return Enumerable.Empty<Reward>();
    }

    public Task GrantToChildAsync(Guid childId, Guid rewardId)
    {
        // Placeholder: no persistence for granted rewards in current model.
        return Task.CompletedTask;
    }

    public async Task AddAsync(Reward entity) =>
        await _dbSet.AddAsync(entity);

    public void Update(Reward entity) =>
        _dbSet.Update(entity);

    public void Remove(Reward entity) =>
        _dbSet.Remove(entity);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);
}

