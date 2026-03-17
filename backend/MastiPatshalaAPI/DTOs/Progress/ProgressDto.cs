using System;
using System.ComponentModel.DataAnnotations;
using MastiPatshalaAPI.Models.Enums;

namespace MastiPatshalaAPI.DTOs.Progress;

public class ProgressDto
{
    [Required]
    public Guid Id { get; set; }

    [Required]
    public Guid ChildId { get; set; }

    [Required]
    public Guid CourseId { get; set; }

    [Required]
    public Guid LessonId { get; set; }

    [Required]
    public ProgressStatus Status { get; set; }

    [Required]
    [Range(0, 100)]
    public byte PercentComplete { get; set; }

    public DateTime? LastAccessedAt { get; set; }
}

