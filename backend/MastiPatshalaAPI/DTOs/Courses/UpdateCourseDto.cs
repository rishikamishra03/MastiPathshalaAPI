using System;
using System.ComponentModel.DataAnnotations;

namespace MastiPatshalaAPI.DTOs.Courses;

public class UpdateCourseDto
{
    [Required, MaxLength(255)]
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    [Range(1, 18)]
    public byte? RecommendedAgeMin { get; set; }

    [Range(1, 18)]
    public byte? RecommendedAgeMax { get; set; }

    public bool IsPublished { get; set; }
}

