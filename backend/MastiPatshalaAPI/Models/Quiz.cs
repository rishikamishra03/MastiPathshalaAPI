using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using MastiPatshalaAPI.Models.Enums;

namespace MastiPatshalaAPI.Models
{
    [Table("Quizzes")]
    [Index(nameof(CourseId))]
    [Index(nameof(LessonId))]
    [Index(nameof(IsActive))]
    public class Quiz
    {
        [Key]
        public Guid Id { get; set; }

        public Guid? CourseId { get; set; }
        public Guid? LessonId { get; set; }

        [Required, MaxLength(255)]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        public QuizType QuizType { get; set; }

        public int? PassingScore { get; set; }
        public int? TimeLimitSec { get; set; }

        [Required]
        public bool IsActive { get; set; } = true;

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(CourseId))]
        public virtual Course? Course { get; set; }

        [ForeignKey(nameof(LessonId))]
        public virtual Lesson? Lesson { get; set; }

        public virtual ICollection<QuizQuestion> Questions { get; set; } = new List<QuizQuestion>();
        public virtual ICollection<QuizAttempt> Attempts { get; set; } = new List<QuizAttempt>();
    }
}
