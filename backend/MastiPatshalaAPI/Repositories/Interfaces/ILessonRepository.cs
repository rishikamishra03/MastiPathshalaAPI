using MastiPatshalaAPI.Models;

namespace MastiPatshalaAPI.Repositories.Interfaces;

public interface ILessonRepository
{
    Task<Lesson?> GetByIdAsync(Guid id);
    Task<IEnumerable<Lesson>> GetAllAsync();
    Task<IEnumerable<Lesson>> GetByCourseIdAsync(Guid courseId);
    Task AddAsync(Lesson entity);
    void Update(Lesson entity);
    void Remove(Lesson entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

