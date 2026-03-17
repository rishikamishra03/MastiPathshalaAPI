using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MastiPatshalaAPI.DTOs.Quizzes;

public class SubmitQuizAttemptDto
{
    [Required]
    public Guid QuizId { get; set; }

    [Required]
    public Guid ChildId { get; set; }

    /// <summary>
    /// Key: QuestionId, Value: given answer (could be JSON or plain text depending on QuestionType).
    /// </summary>
    [Required]
    public Dictionary<Guid, string> Answers { get; set; } = new();

    [Required]
    [Range(1, int.MaxValue)]
    public int MaxScore { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int PassingScore { get; set; }
}

