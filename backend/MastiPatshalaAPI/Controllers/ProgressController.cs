using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MastiPatshalaAPI.Models.Enums;
using MastiPatshalaAPI.Services.Interfaces;

namespace MastiPatshalaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProgressController : ControllerBase
{
    private readonly IProgressService _progressService;

    public ProgressController(IProgressService progressService)
    {
        _progressService = progressService;
    }

    // Parents can view child progress for a course
    [HttpGet("child/{childId:guid}/course/{courseId:guid}")]
    [Authorize(Roles = nameof(UserRole.Parent))]
    public async Task<IActionResult> GetCourseProgress(Guid childId, Guid courseId)
    {
        var progress = await _progressService.GetCourseProgressAsync(childId, courseId);
        return Ok(progress);
    }

    [HttpGet("child/{childId:guid}/courses")]
    [Authorize(Roles = nameof(UserRole.Parent))]
    public async Task<IActionResult> GetAllCoursesProgress(Guid childId)
    {
        var progress = await _progressService.GetAllCoursesProgressAsync(childId);
        return Ok(progress);
    }
}

