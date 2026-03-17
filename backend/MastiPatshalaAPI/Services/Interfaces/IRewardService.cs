using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MastiPatshalaAPI.DTOs.Rewards;

namespace MastiPatshalaAPI.Services.Interfaces;

public interface IRewardService
{
    Task<IEnumerable<RewardDto>> GetAvailableRewardsAsync();
    Task<IEnumerable<RewardDto>> GetChildRewardsAsync(Guid childId);
    Task<RewardGrantResultDto> GrantRewardAsync(GrantRewardDto dto);
}

