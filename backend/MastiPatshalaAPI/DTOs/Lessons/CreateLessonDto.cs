using System;
using System.ComponentModel.DataAnnotations;

namespace MastiPatshalaAPI.DTOs.Lessons;

public class CreateLessonDto
{
    [Required]
    public Guid CourseId { get; set; }

    [Required, MaxLength(255)]
    public string Title { get; set; } = null!;

    [MaxLength(512)]
    public string? ContentUrl { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int Position { get; set; }
}

