using MastiPatshalaAPI.Models;

namespace MastiPatshalaAPI.Repositories.Interfaces;

public interface IChildRepository
{
    Task<Child?> GetByIdAsync(Guid id);
    Task<IEnumerable<Child>> GetAllAsync();
    Task<IEnumerable<Child>> GetByParentIdAsync(int parentId);
    Task<Child?> GetByUserIdAsync(int userId);
    Task AddAsync(Child entity);
    void Update(Child entity);
    void Remove(Child entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

