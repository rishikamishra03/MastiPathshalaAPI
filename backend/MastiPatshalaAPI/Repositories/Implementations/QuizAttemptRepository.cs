using Microsoft.EntityFrameworkCore;
using MastiPatshalaAPI.Data;
using MastiPatshalaAPI.Models;
using MastiPatshalaAPI.Repositories.Interfaces;

namespace MastiPatshalaAPI.Repositories.Implementations;

public class QuizAttemptRepository : IQuizAttemptRepository
{
    private readonly MastiPatshalaDbContext _context;
    private readonly DbSet<QuizAttempt> _dbSet;

    public QuizAttemptRepository(MastiPatshalaDbContext context)
    {
        _context = context;
        _dbSet = context.Set<QuizAttempt>();
    }

    public async Task<QuizAttempt?> GetByIdAsync(Guid id) =>
        await _dbSet.FirstOrDefaultAsync(qa => qa.Id == id);

    public async Task<IEnumerable<QuizAttempt>> GetAllAsync() =>
        await _dbSet.ToListAsync();

    public async Task AddAsync(QuizAttempt entity) =>
        await _dbSet.AddAsync(entity);

    public void Update(QuizAttempt entity) =>
        _dbSet.Update(entity);

    public void Remove(QuizAttempt entity) =>
        _dbSet.Remove(entity);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);
}

