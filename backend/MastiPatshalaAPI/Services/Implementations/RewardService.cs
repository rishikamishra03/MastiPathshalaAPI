using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MastiPatshalaAPI.DTOs.Rewards;
using MastiPatshalaAPI.Models;
using MastiPatshalaAPI.Repositories.Interfaces;
using MastiPatshalaAPI.Services.Interfaces;

namespace MastiPatshalaAPI.Services.Implementations;

public class RewardService : IRewardService
{
    private readonly IRewardRepository _rewardRepository;
    private readonly IChildRepository _childRepository;

    public RewardService(
        IRewardRepository rewardRepository,
        IChildRepository childRepository)
    {
        _rewardRepository = rewardRepository;
        _childRepository = childRepository;
    }

    public async Task<IEnumerable<RewardDto>> GetAvailableRewardsAsync()
    {
        var rewards = await _rewardRepository.GetAllAsync();
        return rewards.Select(MapToDto);
    }

    public async Task<IEnumerable<RewardDto>> GetChildRewardsAsync(Guid childId)
    {
        var rewards = await _rewardRepository.GetByChildIdAsync(childId);
        return rewards.Select(MapToDto);
    }

    public async Task<RewardGrantResultDto> GrantRewardAsync(GrantRewardDto dto)
    {
        var child = await _childRepository.GetByIdAsync(dto.ChildId);
        if (child == null) throw new ArgumentException("Invalid child.", nameof(dto.ChildId));

        var reward = await _rewardRepository.GetByIdAsync(dto.RewardId);
        if (reward == null) throw new ArgumentException("Invalid reward.", nameof(dto.RewardId));

        if (dto.ChildPoints < reward.Points)
        {
            return new RewardGrantResultDto
            {
                Success = false,
                Message = "Not enough points to claim this reward."
            };
        }

        await _rewardRepository.GrantToChildAsync(dto.ChildId, dto.RewardId);
        await _rewardRepository.SaveChangesAsync();

        return new RewardGrantResultDto
        {
            Success = true,
            Message = "Reward granted successfully."
        };
    }

    private static RewardDto MapToDto(Reward reward) =>
        new()
        {
            Id = reward.Id,
            Name = reward.Name,
            Description = reward.Description,
            Points = reward.Points
        };
}

