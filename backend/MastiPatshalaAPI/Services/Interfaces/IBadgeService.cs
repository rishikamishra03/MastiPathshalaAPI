using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MastiPatshalaAPI.DTOs.Badges;

namespace MastiPatshalaAPI.Services.Interfaces;

public interface IBadgeService
{
    Task<IEnumerable<BadgeDto>> GetAllAsync();
    Task<IEnumerable<BadgeDto>> GetChildBadgesAsync(Guid childId);
    Task<EvaluateBadgesResultDto> EvaluateAndGrantBadgesAsync(Guid childId);
}

