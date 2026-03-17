using System;
using System.ComponentModel.DataAnnotations;

namespace MastiPatshalaAPI.DTOs.Children;

public class UpdateChildDto
{
    [Required, MaxLength(255)]
    public string Nickname { get; set; } = null!;

    public DateTime? DateOfBirth { get; set; }

    [MaxLength(512)]
    public string? AvatarUrl { get; set; }
}

