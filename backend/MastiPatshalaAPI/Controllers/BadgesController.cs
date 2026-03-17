using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MastiPatshalaAPI.Models.Enums;
using MastiPatshalaAPI.Services.Interfaces;

namespace MastiPatshalaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BadgesController : ControllerBase
{
    private readonly IBadgeService _badgeService;

    public BadgesController(IBadgeService badgeService)
    {
        _badgeService = badgeService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        var badges = await _badgeService.GetAllAsync();
        return Ok(badges);
    }

    [HttpGet("child/{childId:guid}")]
    [Authorize(Roles = nameof(UserRole.Child) + "," + nameof(UserRole.Parent))]
    public async Task<IActionResult> GetChildBadges(Guid childId)
    {
        var badges = await _badgeService.GetChildBadgesAsync(childId);
        return Ok(badges);
    }

    [HttpPost("evaluate/{childId:guid}")]
    [Authorize(Roles = nameof(UserRole.Parent))]
    public async Task<IActionResult> Evaluate(Guid childId)
    {
        var result = await _badgeService.EvaluateAndGrantBadgesAsync(childId);
        return Ok(result);
    }
}

