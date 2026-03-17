using MastiPatshalaAPI.Models;

namespace MastiPatshalaAPI.Repositories.Interfaces;

public interface IQuizRepository
{
    Task<Quiz?> GetByIdAsync(Guid id);
    Task<IEnumerable<Quiz>> GetAllAsync();
    Task<IEnumerable<Quiz>> GetByLessonIdAsync(Guid lessonId);
    Task AddAsync(Quiz entity);
    void Update(Quiz entity);
    void Remove(Quiz entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

