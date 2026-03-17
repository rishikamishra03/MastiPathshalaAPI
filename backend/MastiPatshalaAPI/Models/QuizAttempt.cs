using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MastiPatshalaAPI.Models
{
    [Table("QuizAttempts")]
    [Index(nameof(QuizId), nameof(ChildId))]
    [Index(nameof(ChildId), nameof(StartedAt))]
    public class QuizAttempt
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid QuizId { get; set; }

        [Required]
        public Guid ChildId { get; set; }

        [Required]
        public DateTime StartedAt { get; set; }

        public DateTime? CompletedAt { get; set; }

        public int? Score { get; set; }
        public int? MaxScore { get; set; }

        public bool? Passed { get; set; }

        [Required]
        public int AttemptNumber { get; set; } = 1;

        public string? AnswersJson { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(QuizId))]
        public virtual Quiz Quiz { get; set; } = null!;

        [ForeignKey(nameof(ChildId))]
        public virtual Child Child { get; set; } = null!;
    }
}
