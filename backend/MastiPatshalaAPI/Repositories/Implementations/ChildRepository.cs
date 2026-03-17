using Microsoft.EntityFrameworkCore;
using MastiPatshalaAPI.Data;
using MastiPatshalaAPI.Models;
using MastiPatshalaAPI.Repositories.Interfaces;

namespace MastiPatshalaAPI.Repositories.Implementations;

public class ChildRepository : IChildRepository
{
    private readonly MastiPatshalaDbContext _context;
    private readonly DbSet<Child> _dbSet;

    public ChildRepository(MastiPatshalaDbContext context)
    {
        _context = context;
        _dbSet = context.Set<Child>();
    }

    public async Task<Child?> GetByIdAsync(Guid id) =>
        await _dbSet.FirstOrDefaultAsync(c => c.Id == id);

    public async Task<IEnumerable<Child>> GetAllAsync() =>
        await _dbSet.ToListAsync();

    public async Task<IEnumerable<Child>> GetByParentIdAsync(int parentId) =>
        await _dbSet.Where(c => c.ParentId == parentId).ToListAsync();

    public async Task<Child?> GetByUserIdAsync(int userId) =>
        await _dbSet.FirstOrDefaultAsync(c => c.UserId == userId);

    public async Task AddAsync(Child entity) =>
        await _dbSet.AddAsync(entity);

    public void Update(Child entity) =>
        _dbSet.Update(entity);

    public void Remove(Child entity) =>
        _dbSet.Remove(entity);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);
}

