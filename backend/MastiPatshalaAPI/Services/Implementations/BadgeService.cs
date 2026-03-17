using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MastiPatshalaAPI.DTOs.Badges;
using MastiPatshalaAPI.Models;
using MastiPatshalaAPI.Repositories.Interfaces;
using MastiPatshalaAPI.Services.Interfaces;

namespace MastiPatshalaAPI.Services.Implementations;

public class BadgeService : IBadgeService
{
    private readonly IBadgeRepository _badgeRepository;
    private readonly IProgressService _progressService;

    public BadgeService(
        IBadgeRepository badgeRepository,
        IProgressService progressService)
    {
        _badgeRepository = badgeRepository;
        _progressService = progressService;
    }

    public async Task<IEnumerable<BadgeDto>> GetAllAsync()
    {
        var badges = await _badgeRepository.GetAllAsync();
        return badges.Select(MapToDto);
    }

    public async Task<IEnumerable<BadgeDto>> GetChildBadgesAsync(Guid childId)
    {
        var badges = await _badgeRepository.GetByChildIdAsync(childId);
        return badges.Select(MapToDto);
    }

    public async Task<EvaluateBadgesResultDto> EvaluateAndGrantBadgesAsync(Guid childId)
    {
        var progress = await _progressService.GetAllCoursesProgressAsync(childId);
        var existingBadges = await _badgeRepository.GetByChildIdAsync(childId);

        var grantedCodes = new List<string>();

        var hasFinisherBadge = existingBadges.Any(b => b.Name == "Course Finisher");
        var anyCompletedCourse = progress.Any(p => p.CompletionPercentage >= 100);

        if (anyCompletedCourse && !hasFinisherBadge)
        {
            await _badgeRepository.GrantBadgeToChildAsync(childId, "Course Finisher");
            grantedCodes.Add("Course Finisher");
        }

        if (grantedCodes.Count > 0)
        {
            await _badgeRepository.SaveChangesAsync();
        }

        return new EvaluateBadgesResultDto
        {
            ChildId = childId,
            GrantedBadgeCodes = grantedCodes
        };
    }

    private static BadgeDto MapToDto(Badge badge) =>
        new()
        {
            Id = badge.Id,
            Name = badge.Name,
            Description = badge.Description,
            IconUrl = badge.IconUrl
        };
}

