using System;
using System.ComponentModel.DataAnnotations;
using MastiPatshalaAPI.Models.Enums;

namespace MastiPatshalaAPI.DTOs.Progress;

public class UpdateProgressDto
{
    [Required]
    public ProgressStatus Status { get; set; }

    [Required]
    [Range(0, 100)]
    public byte PercentComplete { get; set; }
}

