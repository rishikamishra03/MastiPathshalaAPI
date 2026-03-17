using MastiPatshalaAPI.Models;

namespace MastiPatshalaAPI.Repositories.Interfaces;

public interface ICourseRepository
{
    Task<Course?> GetByIdAsync(Guid id);
    Task<IEnumerable<Course>> GetAllAsync();
    Task AddAsync(Course entity);
    void Update(Course entity);
    void Remove(Course entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

