using System;
using System.ComponentModel.DataAnnotations;
using MastiPatshalaAPI.Models.Enums;

namespace MastiPatshalaAPI.DTOs.Quizzes;

public class UpdateQuizDto
{
    [Required, MaxLength(255)]
    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    [Required]
    public QuizType QuizType { get; set; }

    public int? PassingScore { get; set; }

    public int? TimeLimitSec { get; set; }

    public bool IsActive { get; set; }
}

