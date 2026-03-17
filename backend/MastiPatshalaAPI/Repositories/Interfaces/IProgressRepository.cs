using MastiPatshalaAPI.Models;

namespace MastiPatshalaAPI.Repositories.Interfaces;

public interface IProgressRepository
{
    Task<Progress?> GetByIdAsync(Guid id);
    Task<IEnumerable<Progress>> GetAllAsync();
    Task UpdateLessonCompletionAsync(Guid childId, Guid lessonId, bool isCompleted);
    Task AddAsync(Progress entity);
    void Update(Progress entity);
    void Remove(Progress entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

