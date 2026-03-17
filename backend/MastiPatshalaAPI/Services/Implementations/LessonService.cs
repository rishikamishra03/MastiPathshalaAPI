using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MastiPatshalaAPI.DTOs.Lessons;
using MastiPatshalaAPI.Models;
using MastiPatshalaAPI.Repositories.Interfaces;
using MastiPatshalaAPI.Services.Interfaces;

namespace MastiPatshalaAPI.Services.Implementations;

public class LessonService : ILessonService
{
    private readonly ILessonRepository _lessonRepository;
    private readonly ICourseRepository _courseRepository;

    public LessonService(ILessonRepository lessonRepository, ICourseRepository courseRepository)
    {
        _lessonRepository = lessonRepository;
        _courseRepository = courseRepository;
    }

    public async Task<IEnumerable<LessonDto>> GetByCourseIdAsync(Guid courseId)
    {
        var lessons = await _lessonRepository.GetByCourseIdAsync(courseId);
        return lessons.Select(MapToDto);
    }

    public async Task<LessonDto?> GetByIdAsync(Guid id)
    {
        var lesson = await _lessonRepository.GetByIdAsync(id);
        return lesson == null ? null : MapToDto(lesson);
    }

    public async Task<LessonDto> CreateAsync(CreateLessonDto dto)
    {
        var course = await _courseRepository.GetByIdAsync(dto.CourseId);
        if (course == null) throw new ArgumentException("Invalid course.", nameof(dto.CourseId));

        var lesson = new Lesson
        {
            CourseId = dto.CourseId,
            Title = dto.Title,
            ContentUrl = dto.ContentUrl,
            Position = dto.Position,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _lessonRepository.AddAsync(lesson);
        await _lessonRepository.SaveChangesAsync();

        return MapToDto(lesson);
    }

    public async Task<LessonDto?> UpdateAsync(Guid id, UpdateLessonDto dto)
    {
        var lesson = await _lessonRepository.GetByIdAsync(id);
        if (lesson == null) return null;

        lesson.Title = dto.Title;
        lesson.ContentUrl = dto.ContentUrl;
        lesson.Position = dto.Position;
        lesson.UpdatedAt = DateTime.UtcNow;

        _lessonRepository.Update(lesson);
        await _lessonRepository.SaveChangesAsync();

        return MapToDto(lesson);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var lesson = await _lessonRepository.GetByIdAsync(id);
        if (lesson == null) return false;

        _lessonRepository.Remove(lesson);
        await _lessonRepository.SaveChangesAsync();
        return true;
    }

    private static LessonDto MapToDto(Lesson lesson) =>
        new()
        {
            Id = lesson.Id,
            CourseId = lesson.CourseId,
            Title = lesson.Title,
            ContentUrl = lesson.ContentUrl,
            Position = lesson.Position
        };
}

