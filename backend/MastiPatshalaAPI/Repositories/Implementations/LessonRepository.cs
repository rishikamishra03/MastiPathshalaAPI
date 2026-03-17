using Microsoft.EntityFrameworkCore;
using MastiPatshalaAPI.Data;
using MastiPatshalaAPI.Models;
using MastiPatshalaAPI.Repositories.Interfaces;

namespace MastiPatshalaAPI.Repositories.Implementations;

public class LessonRepository : ILessonRepository
{
    private readonly MastiPatshalaDbContext _context;
    private readonly DbSet<Lesson> _dbSet;

    public LessonRepository(MastiPatshalaDbContext context)
    {
        _context = context;
        _dbSet = context.Set<Lesson>();
    }

    public async Task<Lesson?> GetByIdAsync(Guid id) =>
        await _dbSet.FirstOrDefaultAsync(l => l.Id == id);

    public async Task<IEnumerable<Lesson>> GetAllAsync() =>
        await _dbSet.ToListAsync();

    public async Task<IEnumerable<Lesson>> GetByCourseIdAsync(Guid courseId) =>
        await _dbSet.Where(l => l.CourseId == courseId).ToListAsync();

    public async Task AddAsync(Lesson entity) =>
        await _dbSet.AddAsync(entity);

    public void Update(Lesson entity) =>
        _dbSet.Update(entity);

    public void Remove(Lesson entity) =>
        _dbSet.Remove(entity);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);
}

