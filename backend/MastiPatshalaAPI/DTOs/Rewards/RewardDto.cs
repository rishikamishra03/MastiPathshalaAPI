using System;
using System.ComponentModel.DataAnnotations;

namespace MastiPatshalaAPI.DTOs.Rewards;

public class RewardDto
{
    [Required]
    public Guid Id { get; set; }

    [Required, MaxLength(255)]
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int Points { get; set; }
}

