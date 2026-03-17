using Microsoft.EntityFrameworkCore;
using MastiPatshalaAPI.Data;
using MastiPatshalaAPI.Models;
using MastiPatshalaAPI.Repositories.Interfaces;

namespace MastiPatshalaAPI.Repositories.Implementations;

public class ProgressRepository : IProgressRepository
{
    private readonly MastiPatshalaDbContext _context;
    private readonly DbSet<Progress> _dbSet;

    public ProgressRepository(MastiPatshalaDbContext context)
    {
        _context = context;
        _dbSet = context.Set<Progress>();
    }

    public async Task<Progress?> GetByIdAsync(Guid id) =>
        await _dbSet.FirstOrDefaultAsync(p => p.Id == id);

    public async Task<IEnumerable<Progress>> GetAllAsync() =>
        await _dbSet.ToListAsync();

    public async Task AddAsync(Progress entity) =>
        await _dbSet.AddAsync(entity);

    public async Task UpdateLessonCompletionAsync(Guid childId, Guid lessonId, bool isCompleted)
    {
        var progress = await _dbSet.FirstOrDefaultAsync(p => p.ChildId == childId && p.LessonId == lessonId);
        var lesson = await _context.Set<Lesson>().FirstOrDefaultAsync(l => l.Id == lessonId);

        if (progress == null)
        {
            if (lesson == null) return;

            progress = new Progress
            {
                ChildId = childId,
                CourseId = lesson.CourseId,
                LessonId = lessonId,
                Status = isCompleted ? MastiPatshalaAPI.Models.Enums.ProgressStatus.Completed : MastiPatshalaAPI.Models.Enums.ProgressStatus.NotStarted,
                PercentComplete = isCompleted ? (byte)100 : (byte)0,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _dbSet.AddAsync(progress);
        }
        else
        {
            progress.Status = isCompleted ? MastiPatshalaAPI.Models.Enums.ProgressStatus.Completed : MastiPatshalaAPI.Models.Enums.ProgressStatus.NotStarted;
            progress.PercentComplete = isCompleted ? (byte)100 : (byte)0;
            progress.UpdatedAt = DateTime.UtcNow;
            _dbSet.Update(progress);
        }
    }

    public void Update(Progress entity) =>
        _dbSet.Update(entity);

    public void Remove(Progress entity) =>
        _dbSet.Remove(entity);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);
}

