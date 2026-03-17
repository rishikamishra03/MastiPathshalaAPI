using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MastiPatshalaAPI.DTOs.GameScores;
using MastiPatshalaAPI.Models.Enums;
using MastiPatshalaAPI.Services.Interfaces;

namespace MastiPatshalaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GameScoresController : ControllerBase
{
    private readonly IGameScoreService _gameScoreService;

    public GameScoresController(IGameScoreService gameScoreService)
    {
        _gameScoreService = gameScoreService;
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Child))]
    public async Task<IActionResult> Submit([FromBody] SubmitGameScoreDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        await _gameScoreService.SubmitScoreAsync(dto);
        return StatusCode(201);
    }

    [HttpGet("child/{childId:guid}")]
    [Authorize(Roles = nameof(UserRole.Child) + "," + nameof(UserRole.Parent))]
    public async Task<IActionResult> GetChildScores(Guid childId)
    {
        var scores = await _gameScoreService.GetChildScoresAsync(childId);
        return Ok(scores);
    }

    [HttpGet("leaderboard")]
    [AllowAnonymous]
    public async Task<IActionResult> GetLeaderboard([FromQuery] string gameName, [FromQuery] int top = 10)
    {
        if (string.IsNullOrWhiteSpace(gameName)) return BadRequest("gameName is required.");

        var scores = await _gameScoreService.GetLeaderboardAsync(gameName, top);
        return Ok(scores);
    }
}

