using System;
using System.ComponentModel.DataAnnotations;
using MastiPatshalaAPI.Models.Enums;

namespace MastiPatshalaAPI.DTOs.QuizQuestions;

public class QuizQuestionDto
{
    [Required]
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
}

