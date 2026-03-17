using System;
using System.ComponentModel.DataAnnotations;

namespace MastiPatshalaAPI.DTOs.Courses;

public class CourseDto
{
    [Required]
    public Guid Id { get; set; }

    [Required, MaxLength(255)]
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public byte? RecommendedAgeMin { get; set; }

    public byte? RecommendedAgeMax { get; set; }

    public bool IsPublished { get; set; }
}

