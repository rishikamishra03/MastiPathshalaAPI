using Microsoft.EntityFrameworkCore;
using MastiPatshalaAPI.Data;
using MastiPatshalaAPI.Models;
using MastiPatshalaAPI.Repositories.Interfaces;

namespace MastiPatshalaAPI.Repositories.Implementations;

public class BadgeRepository : IBadgeRepository
{
    private readonly MastiPatshalaDbContext _context;
    private readonly DbSet<Badge> _dbSet;

    public BadgeRepository(MastiPatshalaDbContext context)
    {
        _context = context;
        _dbSet = context.Set<Badge>();
    }

    public async Task<Badge?> GetByIdAsync(Guid id) =>
        await _dbSet.FirstOrDefaultAsync(b => b.Id == id);

    public async Task<IEnumerable<Badge>> GetAllAsync() =>
        await _dbSet.ToListAsync();

    public async Task<IEnumerable<Badge>> GetByChildIdAsync(Guid childId)
    {
        // No child-badge relation defined in the current model. Return empty list as a placeholder.
        return Enumerable.Empty<Badge>();
    }

    public Task GrantBadgeToChildAsync(Guid childId, string badgeCode)
    {
        // Placeholder: no persistence for granted badges in current model.
        return Task.CompletedTask;
    }

    public async Task AddAsync(Badge entity) =>
        await _dbSet.AddAsync(entity);

    public void Update(Badge entity) =>
        _dbSet.Update(entity);

    public void Remove(Badge entity) =>
        _dbSet.Remove(entity);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);
}

