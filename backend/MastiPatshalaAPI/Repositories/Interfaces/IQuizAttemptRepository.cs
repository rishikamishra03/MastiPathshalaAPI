using MastiPatshalaAPI.Models;

namespace MastiPatshalaAPI.Repositories.Interfaces;

public interface IQuizAttemptRepository
{
    Task<QuizAttempt?> GetByIdAsync(Guid id);
    Task<IEnumerable<QuizAttempt>> GetAllAsync();
    Task AddAsync(QuizAttempt entity);
    void Update(QuizAttempt entity);
    void Remove(QuizAttempt entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

