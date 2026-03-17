using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MastiPatshalaAPI.DTOs.Courses;

namespace MastiPatshalaAPI.Services.Interfaces;

public interface ICourseService
{
    Task<IEnumerable<CourseDto>> GetAllAsync();
    Task<CourseDto?> GetByIdAsync(Guid id);
    Task<CourseDto> CreateAsync(CreateCourseDto dto);
    Task<CourseDto?> UpdateAsync(Guid id, UpdateCourseDto dto);
    Task<bool> DeleteAsync(Guid id);
}

