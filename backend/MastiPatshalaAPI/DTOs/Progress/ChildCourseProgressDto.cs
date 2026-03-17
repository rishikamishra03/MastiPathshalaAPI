using System;
using System.ComponentModel.DataAnnotations;

namespace MastiPatshalaAPI.DTOs.Progress;

public class ChildCourseProgressDto
{
    [Required]
    public Guid ChildId { get; set; }

    [Required]
    public Guid CourseId { get; set; }

    [Required]
    public int CompletedLessons { get; set; }

    [Required]
    public int TotalLessons { get; set; }

    [Required]
    [Range(0, 100)]
    public byte CompletionPercentage { get; set; }
}

