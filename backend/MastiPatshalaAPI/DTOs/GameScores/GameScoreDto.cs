using System;
using System.ComponentModel.DataAnnotations;

namespace MastiPatshalaAPI.DTOs.GameScores;

public class GameScoreDto
{
    [Required]
    public Guid Id { get; set; }

    [Required]
    public Guid ChildId { get; set; }

    [Required, MaxLength(255)]
    public string GameName { get; set; } = null!;

    [MaxLength(100)]
    public string? Level { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int Score { get; set; }

    [Range(0, int.MaxValue)]
    public int? MaxScore { get; set; }

    [Required]
    public DateTime AchievedAt { get; set; }
}

