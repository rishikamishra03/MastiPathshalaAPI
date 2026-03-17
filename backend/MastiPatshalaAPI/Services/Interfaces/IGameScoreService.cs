using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MastiPatshalaAPI.DTOs.GameScores;

namespace MastiPatshalaAPI.Services.Interfaces;

public interface IGameScoreService
{
    Task SubmitScoreAsync(SubmitGameScoreDto dto);
    Task<IEnumerable<GameScoreDto>> GetChildScoresAsync(Guid childId);
    Task<IEnumerable<GameScoreDto>> GetLeaderboardAsync(string gameName, int top = 10);
}

