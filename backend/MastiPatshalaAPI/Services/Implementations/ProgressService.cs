using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MastiPatshalaAPI.DTOs.Progress;
using MastiPatshalaAPI.Models;
using MastiPatshalaAPI.Repositories.Interfaces;
using MastiPatshalaAPI.Services.Interfaces;

namespace MastiPatshalaAPI.Services.Implementations;

public class ProgressService : IProgressService
{
    private readonly IProgressRepository _progressRepository;
    private readonly ILessonRepository _lessonRepository;

    public ProgressService(
        IProgressRepository progressRepository,
        ILessonRepository lessonRepository)
    {
        _progressRepository = progressRepository;
        _lessonRepository = lessonRepository;
    }

    public async Task<ChildCourseProgressDto> GetCourseProgressAsync(Guid childId, Guid courseId)
    {
        var allProgress = await _progressRepository.GetAllAsync();
        var allLessons = await _lessonRepository.GetAllAsync();

        var courseLessons = allLessons.Where(l => l.CourseId == courseId).ToList();
        var totalLessons = courseLessons.Count;

        var completedLessons = allProgress.Count(p => p.ChildId == childId && p.CourseId == courseId && p.Status == MastiPatshalaAPI.Models.Enums.ProgressStatus.Completed);

        var completion = totalLessons == 0 ? (byte)0 : (byte)(completedLessons * 100 / totalLessons);

        return new ChildCourseProgressDto
        {
            ChildId = childId,
            CourseId = courseId,
            CompletedLessons = completedLessons,
            TotalLessons = totalLessons,
            CompletionPercentage = completion
        };
    }

    public async Task<IEnumerable<ChildCourseProgressDto>> GetAllCoursesProgressAsync(Guid childId)
    {
        var allProgress = await _progressRepository.GetAllAsync();
        var allLessons = await _lessonRepository.GetAllAsync();

        var courseIds = allLessons.Select(l => l.CourseId).Distinct();

        var results = new List<ChildCourseProgressDto>();

        foreach (var courseId in courseIds)
        {
            var courseLessons = allLessons.Where(l => l.CourseId == courseId).ToList();
            var totalLessons = courseLessons.Count;
            var completedLessons = allProgress.Count(p => p.ChildId == childId && p.CourseId == courseId && p.Status == MastiPatshalaAPI.Models.Enums.ProgressStatus.Completed);
            var completion = totalLessons == 0 ? (byte)0 : (byte)(completedLessons * 100 / totalLessons);

            results.Add(new ChildCourseProgressDto
            {
                ChildId = childId,
                CourseId = courseId,
                CompletedLessons = completedLessons,
                TotalLessons = totalLessons,
                CompletionPercentage = completion
            });
        }

        return results;
    }

    public async Task UpdateLessonCompletionAsync(Guid childId, Guid lessonId, bool isCompleted)
    {
        var lesson = await _lessonRepository.GetByIdAsync(lessonId);
        if (lesson == null) throw new ArgumentException("Invalid lesson.", nameof(lessonId));

        await _progressRepository.UpdateLessonCompletionAsync(childId, lessonId, isCompleted);
        await _progressRepository.SaveChangesAsync();
    }

    // Mapping helper removed in favor of inline mapping above
}

