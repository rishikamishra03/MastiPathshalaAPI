using Microsoft.EntityFrameworkCore;
using MastiPatshalaAPI.Data;
using MastiPatshalaAPI.Models;
using MastiPatshalaAPI.Repositories.Interfaces;

namespace MastiPatshalaAPI.Repositories.Implementations;

public class QuizQuestionRepository : IQuizQuestionRepository
{
    private readonly MastiPatshalaDbContext _context;
    private readonly DbSet<QuizQuestion> _dbSet;

    public QuizQuestionRepository(MastiPatshalaDbContext context)
    {
        _context = context;
        _dbSet = context.Set<QuizQuestion>();
    }

    public async Task<QuizQuestion?> GetByIdAsync(Guid id) =>
        await _dbSet.FirstOrDefaultAsync(qq => qq.Id == id);

    public async Task<IEnumerable<QuizQuestion>> GetAllAsync() =>
        await _dbSet.ToListAsync();

    public async Task AddAsync(QuizQuestion entity) =>
        await _dbSet.AddAsync(entity);

    public void Update(QuizQuestion entity) =>
        _dbSet.Update(entity);

    public void Remove(QuizQuestion entity) =>
        _dbSet.Remove(entity);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);
}

