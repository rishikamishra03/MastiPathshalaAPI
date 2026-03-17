using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MastiPatshalaAPI.DTOs.Lessons;

namespace MastiPatshalaAPI.Services.Interfaces;

public interface ILessonService
{
    Task<IEnumerable<LessonDto>> GetByCourseIdAsync(Guid courseId);
    Task<LessonDto?> GetByIdAsync(Guid id);
    Task<LessonDto> CreateAsync(CreateLessonDto dto);
    Task<LessonDto?> UpdateAsync(Guid id, UpdateLessonDto dto);
    Task<bool> DeleteAsync(Guid id);
}

