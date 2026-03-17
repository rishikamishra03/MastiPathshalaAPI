using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MastiPatshalaAPI.Models;

[Table("Lessons")]
[Index(nameof(CourseId))]
public class Lesson
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid CourseId { get; set; }

    [Required, MaxLength(255)]
    public string Title { get; set; } = null!;

    [MaxLength(512)]
    public string? ContentUrl { get; set; }

    [Required]
    public int Position { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }

    [Required]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey(nameof(CourseId))]
    public virtual Course Course { get; set; } = null!;

    public virtual ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
    public virtual ICollection<Progress> ProgressRecords { get; set; } = new List<Progress>();
}

