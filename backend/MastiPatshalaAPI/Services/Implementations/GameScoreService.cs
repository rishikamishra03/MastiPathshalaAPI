using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MastiPatshalaAPI.DTOs.GameScores;
using MastiPatshalaAPI.Models;
using MastiPatshalaAPI.Repositories.Interfaces;
using MastiPatshalaAPI.Services.Interfaces;

namespace MastiPatshalaAPI.Services.Implementations;

public class GameScoreService : IGameScoreService
{
    private readonly IGameScoreRepository _gameScoreRepository;
    private readonly IChildRepository _childRepository;

    public GameScoreService(
        IGameScoreRepository gameScoreRepository,
        IChildRepository childRepository)
    {
        _gameScoreRepository = gameScoreRepository;
        _childRepository = childRepository;
    }

    public async Task SubmitScoreAsync(SubmitGameScoreDto dto)
    {
        var child = await _childRepository.GetByIdAsync(dto.ChildId);
        if (child == null) throw new ArgumentException("Invalid child.", nameof(dto.ChildId));

        var score = new GameScore
        {
            ChildId = dto.ChildId,
            GameName = dto.GameName,
            Level = dto.Level,
            Score = dto.Score,
            MaxScore = dto.MaxScore,
            AchievedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _gameScoreRepository.AddAsync(score);
        await _gameScoreRepository.SaveChangesAsync();
    }

    public async Task<IEnumerable<GameScoreDto>> GetChildScoresAsync(Guid childId)
    {
        var scores = await _gameScoreRepository.GetByChildIdAsync(childId);
        return scores.Select(MapToDto);
    }

    public async Task<IEnumerable<GameScoreDto>> GetLeaderboardAsync(string gameName, int top = 10)
    {
        var scores = await _gameScoreRepository.GetTopScoresAsync(gameName, top);
        return scores.Select(MapToDto);
    }

    private static GameScoreDto MapToDto(GameScore score) =>
        new()
        {
            Id = score.Id,
            ChildId = score.ChildId,
            GameName = score.GameName,
            Level = score.Level,
            Score = score.Score,
            MaxScore = score.MaxScore,
            AchievedAt = score.AchievedAt
        };
}

