using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using MastiPatshalaAPI.Models.Enums;

namespace MastiPatshalaAPI.Models
{
    [Table("Progress")]
    [Index(nameof(ChildId), nameof(CourseId))]
    [Index(nameof(ChildId), nameof(LessonId), IsUnique = true)]
    public class Progress
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid ChildId { get; set; }

        [Required]
        public Guid CourseId { get; set; }

        [Required]
        public Guid LessonId { get; set; }

        [Required]
        public ProgressStatus Status { get; set; } = ProgressStatus.NotStarted;

        [Required]
        public byte PercentComplete { get; set; } = 0;

        public DateTime? LastAccessedAt { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(ChildId))]
        public virtual Child Child { get; set; } = null!;

        [ForeignKey(nameof(CourseId))]
        public virtual Course Course { get; set; } = null!;

        [ForeignKey(nameof(LessonId))]
        public virtual Lesson Lesson { get; set; } = null!;
    }
}
