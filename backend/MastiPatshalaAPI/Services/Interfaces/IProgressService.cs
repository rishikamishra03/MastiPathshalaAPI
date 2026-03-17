using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MastiPatshalaAPI.DTOs.Progress;

namespace MastiPatshalaAPI.Services.Interfaces;

public interface IProgressService
{
    Task<ChildCourseProgressDto> GetCourseProgressAsync(Guid childId, Guid courseId);
    Task<IEnumerable<ChildCourseProgressDto>> GetAllCoursesProgressAsync(Guid childId);
    Task UpdateLessonCompletionAsync(Guid childId, Guid lessonId, bool isCompleted);
}

