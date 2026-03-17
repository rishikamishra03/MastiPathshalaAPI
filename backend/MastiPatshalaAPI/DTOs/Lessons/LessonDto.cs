using System;
using System.ComponentModel.DataAnnotations;

namespace MastiPatshalaAPI.DTOs.Lessons;

public class LessonDto
{
    [Required]
    public Guid Id { get; set; }

    [Required]
    public Guid CourseId { get; set; }

    [Required, MaxLength(255)]
    public string Title { get; set; } = null!;

    [MaxLength(512)]
    public string? ContentUrl { get; set; }

    [Required]
    public int Position { get; set; }
}

