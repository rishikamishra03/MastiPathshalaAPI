using System;
using System.ComponentModel.DataAnnotations;

namespace MastiPatshalaAPI.DTOs.GameScores;

public class UpdateGameScoreDto
{
    [MaxLength(100)]
    public string? Level { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int Score { get; set; }

    [Range(0, int.MaxValue)]
    public int? MaxScore { get; set; }
}

