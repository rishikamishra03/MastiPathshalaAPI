using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MastiPatshalaAPI.DTOs.Quizzes;

namespace MastiPatshalaAPI.Services.Interfaces;

public interface IQuizService
{
    Task<QuizDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<QuizDto>> GetByLessonIdAsync(Guid lessonId);
    Task<QuizDto> CreateAsync(CreateQuizDto dto);
    Task<QuizDto?> UpdateAsync(Guid id, UpdateQuizDto dto);
    Task<bool> DeleteAsync(Guid id);

    Task<QuizAttemptResultDto> SubmitAttemptAsync(SubmitQuizAttemptDto dto);
}

