using System;
using System.ComponentModel.DataAnnotations;

namespace MastiPatshalaAPI.DTOs.Rewards;

public class GrantRewardDto
{
    [Required]
    public Guid ChildId { get; set; }

    [Required]
    public Guid RewardId { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int ChildPoints { get; set; }
}

