using System;
using System.ComponentModel.DataAnnotations;

namespace MastiPatshalaAPI.DTOs.Badges;

public class BadgeDto
{
    [Required]
    public Guid Id { get; set; }

    [Required, MaxLength(255)]
    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    [MaxLength(512)]
    public string? IconUrl { get; set; }
}

