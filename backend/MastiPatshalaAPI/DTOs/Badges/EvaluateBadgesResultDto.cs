using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MastiPatshalaAPI.DTOs.Badges;

public class EvaluateBadgesResultDto
{
    [Required]
    public Guid ChildId { get; set; }

    [Required]
    public List<string> GrantedBadgeCodes { get; set; } = new();
}

