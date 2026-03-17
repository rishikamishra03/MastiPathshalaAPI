using System;
using System.ComponentModel.DataAnnotations;
using MastiPatshalaAPI.Models.Enums;

namespace MastiPatshalaAPI.DTOs.Progress;

public class CreateProgressDto
{
    [Required]
    public Guid ChildId { get; set; }

    [Required]
    public Guid CourseId { get; set; }

    [Required]
    public Guid LessonId { get; set; }

    public ProgressStatus Status { get; set; } = ProgressStatus.NotStarted;
}

