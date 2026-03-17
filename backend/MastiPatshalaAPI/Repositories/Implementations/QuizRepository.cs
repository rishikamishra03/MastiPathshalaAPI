using Microsoft.EntityFrameworkCore;
using MastiPatshalaAPI.Data;
using MastiPatshalaAPI.Models;
using MastiPatshalaAPI.Repositories.Interfaces;

namespace MastiPatshalaAPI.Repositories.Implementations;

public class QuizRepository : IQuizRepository
{
    private readonly MastiPatshalaDbContext _context;
    private readonly DbSet<Quiz> _dbSet;

    public QuizRepository(MastiPatshalaDbContext context)
    {
        _context = context;
        _dbSet = context.Set<Quiz>();
    }

    public async Task<Quiz?> GetByIdAsync(Guid id) =>
        await _dbSet.FirstOrDefaultAsync(q => q.Id == id);

    public async Task<IEnumerable<Quiz>> GetAllAsync() =>
        await _dbSet.ToListAsync();

    public async Task<IEnumerable<Quiz>> GetByLessonIdAsync(Guid lessonId) =>
        await _dbSet.Where(q => q.LessonId == lessonId).ToListAsync();

    public async Task AddAsync(Quiz entity) =>
        await _dbSet.AddAsync(entity);

    public void Update(Quiz entity) =>
        _dbSet.Update(entity);

    public void Remove(Quiz entity) =>
        _dbSet.Remove(entity);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);
}

