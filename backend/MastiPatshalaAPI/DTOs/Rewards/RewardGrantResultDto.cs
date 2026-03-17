using System;
using System.ComponentModel.DataAnnotations;

namespace MastiPatshalaAPI.DTOs.Rewards;

public class RewardGrantResultDto
{
    [Required]
    public bool Success { get; set; }

    [Required]
    [MaxLength(512)]
    public string Message { get; set; } = null!;
}

