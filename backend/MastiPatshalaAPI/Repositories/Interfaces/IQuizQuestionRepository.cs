using MastiPatshalaAPI.Models;

namespace MastiPatshalaAPI.Repositories.Interfaces;

public interface IQuizQuestionRepository
{
    Task<QuizQuestion?> GetByIdAsync(Guid id);
    Task<IEnumerable<QuizQuestion>> GetAllAsync();
    Task AddAsync(QuizQuestion entity);
    void Update(QuizQuestion entity);
    void Remove(QuizQuestion entity);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

