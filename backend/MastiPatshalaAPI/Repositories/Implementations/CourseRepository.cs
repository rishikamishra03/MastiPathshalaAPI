using Microsoft.EntityFrameworkCore;
using MastiPatshalaAPI.Data;
using MastiPatshalaAPI.Models;
using MastiPatshalaAPI.Repositories.Interfaces;

namespace MastiPatshalaAPI.Repositories.Implementations;

public class CourseRepository : ICourseRepository
{
    private readonly MastiPatshalaDbContext _context;
    private readonly DbSet<Course> _dbSet;

    public CourseRepository(MastiPatshalaDbContext context)
    {
        _context = context;
        _dbSet = context.Set<Course>();
    }

    public async Task<Course?> GetByIdAsync(Guid id) =>
        await _dbSet.FirstOrDefaultAsync(c => c.Id == id);

    public async Task<IEnumerable<Course>> GetAllAsync() =>
        await _dbSet.ToListAsync();

    public async Task AddAsync(Course entity) =>
        await _dbSet.AddAsync(entity);

    public void Update(Course entity) =>
        _dbSet.Update(entity);

    public void Remove(Course entity) =>
        _dbSet.Remove(entity);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);
}

