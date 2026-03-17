using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MastiPatshalaAPI.DTOs.Quizzes;
using MastiPatshalaAPI.Models;
using MastiPatshalaAPI.Repositories.Interfaces;
using MastiPatshalaAPI.Services.Interfaces;

namespace MastiPatshalaAPI.Services.Implementations;

public class QuizService : IQuizService
{
    private readonly IQuizRepository _quizRepository;
    private readonly IQuizAttemptRepository _quizAttemptRepository;
    private readonly ILessonRepository _lessonRepository;

    public QuizService(
        IQuizRepository quizRepository,
        IQuizAttemptRepository quizAttemptRepository,
        ILessonRepository lessonRepository)
    {
        _quizRepository = quizRepository;
        _quizAttemptRepository = quizAttemptRepository;
        _lessonRepository = lessonRepository;
    }

    public async Task<QuizDto?> GetByIdAsync(Guid id)
    {
        var quiz = await _quizRepository.GetByIdAsync(id);
        return quiz == null ? null : MapToDto(quiz);
    }

    public async Task<IEnumerable<QuizDto>> GetByLessonIdAsync(Guid lessonId)
    {
        var quizzes = await _quizRepository.GetByLessonIdAsync(lessonId);
        return quizzes.Select(MapToDto);
    }

    public async Task<QuizDto> CreateAsync(CreateQuizDto dto)
    {
        if (dto.LessonId.HasValue)
        {
            var lesson = await _lessonRepository.GetByIdAsync(dto.LessonId.Value);
            if (lesson == null) throw new ArgumentException("Invalid lesson.", nameof(dto.LessonId));
        }

        var quiz = new Quiz
        {
            CourseId = dto.CourseId,
            LessonId = dto.LessonId,
            Title = dto.Title,
            Description = dto.Description,
            QuizType = dto.QuizType,
            PassingScore = dto.PassingScore,
            TimeLimitSec = dto.TimeLimitSec,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _quizRepository.AddAsync(quiz);
        await _quizRepository.SaveChangesAsync();

        return MapToDto(quiz);
    }

    public async Task<QuizDto?> UpdateAsync(Guid id, UpdateQuizDto dto)
    {
        var quiz = await _quizRepository.GetByIdAsync(id);
        if (quiz == null) return null;

        quiz.Title = dto.Title;
        quiz.Description = dto.Description;
        quiz.QuizType = dto.QuizType;
        quiz.PassingScore = dto.PassingScore;
        quiz.TimeLimitSec = dto.TimeLimitSec;
        quiz.IsActive = dto.IsActive;
        quiz.UpdatedAt = DateTime.UtcNow;

        _quizRepository.Update(quiz);
        await _quizRepository.SaveChangesAsync();

        return MapToDto(quiz);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var quiz = await _quizRepository.GetByIdAsync(id);
        if (quiz == null) return false;

        _quizRepository.Remove(quiz);
        await _quizRepository.SaveChangesAsync();
        return true;
    }

    public async Task<QuizAttemptResultDto> SubmitAttemptAsync(SubmitQuizAttemptDto dto)
    {
        var quiz = await _quizRepository.GetByIdAsync(dto.QuizId);
        if (quiz == null) throw new ArgumentException("Invalid quiz.", nameof(dto.QuizId));

        var score = CalculateScore(dto);

        var attempt = new QuizAttempt
        {
            QuizId = dto.QuizId,
            ChildId = dto.ChildId,
            StartedAt = DateTime.UtcNow,
            CompletedAt = DateTime.UtcNow,
            Score = score,
            MaxScore = dto.MaxScore,
            Passed = score >= dto.PassingScore,
            AttemptNumber = 1,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _quizAttemptRepository.AddAsync(attempt);
        await _quizAttemptRepository.SaveChangesAsync();

        return new QuizAttemptResultDto
        {
            QuizId = quiz.Id,
            ChildId = dto.ChildId,
            Score = score,
            Passed = score >= dto.PassingScore
        };
    }

    private int CalculateScore(SubmitQuizAttemptDto dto)
    {
        // TODO: Implement actual scoring logic based on questions/answers DTOs
        return dto.MaxScore;
    }

    private static QuizDto MapToDto(Quiz quiz) =>
        new()
        {
            Id = quiz.Id,
            CourseId = quiz.CourseId,
            LessonId = quiz.LessonId,
            Title = quiz.Title,
            Description = quiz.Description,
            QuizType = quiz.QuizType,
            PassingScore = quiz.PassingScore,
            TimeLimitSec = quiz.TimeLimitSec,
            IsActive = quiz.IsActive
        };
}

