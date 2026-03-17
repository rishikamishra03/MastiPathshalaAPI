using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MastiPatshalaAPI.DTOs.Courses;
using MastiPatshalaAPI.Models;
using MastiPatshalaAPI.Repositories.Interfaces;
using MastiPatshalaAPI.Services.Interfaces;

namespace MastiPatshalaAPI.Services.Implementations;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;

    public CourseService(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    public async Task<IEnumerable<CourseDto>> GetAllAsync()
    {
        var courses = await _courseRepository.GetAllAsync();
        return courses.Select(MapToDto);
    }

    public async Task<CourseDto?> GetByIdAsync(Guid id)
    {
        var course = await _courseRepository.GetByIdAsync(id);
        return course == null ? null : MapToDto(course);
    }

    public async Task<CourseDto> CreateAsync(CreateCourseDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            throw new ArgumentException("Course title is required.", nameof(dto.Title));
        }

        var course = new Course
        {
            Title = dto.Title,
            Description = dto.Description,
            RecommendedAgeMin = dto.RecommendedAgeMin,
            RecommendedAgeMax = dto.RecommendedAgeMax,
            IsPublished = dto.IsPublished,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _courseRepository.AddAsync(course);
        await _courseRepository.SaveChangesAsync();

        return MapToDto(course);
    }

    public async Task<CourseDto?> UpdateAsync(Guid id, UpdateCourseDto dto)
    {
        var course = await _courseRepository.GetByIdAsync(id);
        if (course == null) return null;

        course.Title = dto.Title;
        course.Description = dto.Description;
        course.RecommendedAgeMin = dto.RecommendedAgeMin;
        course.RecommendedAgeMax = dto.RecommendedAgeMax;
        course.IsPublished = dto.IsPublished;
        course.UpdatedAt = DateTime.UtcNow;

        _courseRepository.Update(course);
        await _courseRepository.SaveChangesAsync();

        return MapToDto(course);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var course = await _courseRepository.GetByIdAsync(id);
        if (course == null) return false;

        _courseRepository.Remove(course);
        await _courseRepository.SaveChangesAsync();
        return true;
    }

    private static CourseDto MapToDto(Course course) =>
        new()
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            RecommendedAgeMin = course.RecommendedAgeMin,
            RecommendedAgeMax = course.RecommendedAgeMax,
            IsPublished = course.IsPublished
        };
}

