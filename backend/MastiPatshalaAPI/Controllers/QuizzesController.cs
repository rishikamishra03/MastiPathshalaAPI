using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MastiPatshalaAPI.DTOs.Quizzes;
using MastiPatshalaAPI.Models.Enums;
using MastiPatshalaAPI.Services.Interfaces;

namespace MastiPatshalaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuizzesController : ControllerBase
{
    private readonly IQuizService _quizService;

    public QuizzesController(IQuizService quizService)
    {
        _quizService = quizService;
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id)
    {
        var quiz = await _quizService.GetByIdAsync(id);
        return quiz is null ? NotFound() : Ok(quiz);
    }

    [HttpGet("by-lesson/{lessonId:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByLesson(Guid lessonId)
    {
        var quizzes = await _quizService.GetByLessonIdAsync(lessonId);
        return Ok(quizzes);
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<IActionResult> Create([FromBody] CreateQuizDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var created = await _quizService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateQuizDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var updated = await _quizService.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _quizService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{id:guid}/attempts")]
    [Authorize(Roles = nameof(UserRole.Child))]
    public async Task<IActionResult> SubmitAttempt(Guid id, [FromBody] SubmitQuizAttemptDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        if (dto.QuizId != id) return BadRequest("Mismatched quiz id.");

        var result = await _quizService.SubmitAttemptAsync(dto);
        return Ok(result);
    }
}

