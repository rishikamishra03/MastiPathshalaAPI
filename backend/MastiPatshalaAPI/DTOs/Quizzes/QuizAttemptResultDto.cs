using System;
using System.ComponentModel.DataAnnotations;

namespace MastiPatshalaAPI.DTOs.Quizzes;

public class QuizAttemptResultDto
{
    [Required]
    public Guid QuizId { get; set; }

    [Required]
    public Guid ChildId { get; set; }

    [Required]
    public int Score { get; set; }

    [Required]
    public bool Passed { get; set; }
}

