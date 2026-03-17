using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MastiPatshalaAPI.Models;

[Table("Courses")]
[Index(nameof(CreatedById))]
[Index(nameof(IsPublished))]
public class Course
{
    [Key]
    public Guid Id { get; set; }

    [Required, MaxLength(255)]
    public string Title { get; set; } = null!;

    [MaxLength(100)]
    public string Category { get; set; } = "General";

    public string? Description { get; set; }

    public byte? RecommendedAgeMin { get; set; }
    public byte? RecommendedAgeMax { get; set; }

    public int? CreatedById { get; set; }

    [Required]
    public bool IsPublished { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }

    [Required]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey(nameof(CreatedById))]
    public virtual User? CreatedBy { get; set; }

    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    public virtual ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
    public virtual ICollection<Progress> ProgressRecords { get; set; } = new List<Progress>();
}

