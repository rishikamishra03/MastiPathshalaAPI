using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MastiPatshalaAPI.DTOs.Rewards;
using MastiPatshalaAPI.Models.Enums;
using MastiPatshalaAPI.Services.Interfaces;

namespace MastiPatshalaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RewardsController : ControllerBase
{
    private readonly IRewardService _rewardService;

    public RewardsController(IRewardService rewardService)
    {
        _rewardService = rewardService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAvailable()
    {
        var rewards = await _rewardService.GetAvailableRewardsAsync();
        return Ok(rewards);
    }

    [HttpGet("child/{childId:guid}")]
    [Authorize(Roles = nameof(UserRole.Child) + "," + nameof(UserRole.Parent))]
    public async Task<IActionResult> GetChildRewards(Guid childId)
    {
        var rewards = await _rewardService.GetChildRewardsAsync(childId);
        return Ok(rewards);
    }

    [HttpPost("grant")]
    [Authorize(Roles = nameof(UserRole.Parent))]
    public async Task<IActionResult> Grant([FromBody] GrantRewardDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var result = await _rewardService.GrantRewardAsync(dto);
        if (!result.Success) return BadRequest(result);

        return Ok(result);
    }
}

