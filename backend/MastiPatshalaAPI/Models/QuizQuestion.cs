using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using MastiPatshalaAPI.Models.Enums;

namespace MastiPatshalaAPI.Models
{
    [Table("QuizQuestions")]
    [Index(nameof(QuizId))]
    public class QuizQuestion
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid QuizId { get; set; }

        [Required]
        public string QuestionText { get; set; } = null!;

        [Required]
        public QuestionType QuestionType { get; set; }

        public string? OptionsJson { get; set; }

        [Required]
        public string CorrectAnswer { get; set; } = null!;

        [Required]
        public int Position { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(QuizId))]
        public virtual Quiz Quiz { get; set; } = null!;
    }
}
