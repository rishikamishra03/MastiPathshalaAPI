using MastiPatshalaAPI.Models;

namespace MastiPatshalaAPI.Repositories.Interfaces;

public interface IBadgeRepository
{
    Task<Badge?> GetByIdAsync(Guid id);
    Task<IEnumerable<Badge>> GetAllAsync();
    Task<IEnumerable<Badge>> GetByChildIdAsync(Guid childId);
    Task GrantBadgeToChildAsync(Guid childId, string badgeCode);
    Task AddAsync(Badge entity);
    void Update(Badge entity);
    void Remove(Badge entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

