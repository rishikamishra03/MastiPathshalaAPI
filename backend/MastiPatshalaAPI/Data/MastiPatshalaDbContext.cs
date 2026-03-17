using Microsoft.EntityFrameworkCore;
using MastiPatshalaAPI.Models;

namespace MastiPatshalaAPI.Data;

public class MastiPatshalaDbContext : DbContext
{
    public MastiPatshalaDbContext(DbContextOptions<MastiPatshalaDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Child> Children => Set<Child>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<QuizQuestion> QuizQuestions => Set<QuizQuestion>();
    public DbSet<QuizAttempt> QuizAttempts => Set<QuizAttempt>();
    public DbSet<Progress> ProgressRecords => Set<Progress>();
    public DbSet<Reward> Rewards => Set<Reward>();
    public DbSet<Badge> Badges => Set<Badge>();
    public DbSet<GameScore> GameScores => Set<GameScore>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Relationships are inferred from navigation and FK properties.
        // Add explicit Fluent API configuration here later if you introduce
        // more complex relationships or constraints that data annotations
        // cannot express cleanly.
    }
}

