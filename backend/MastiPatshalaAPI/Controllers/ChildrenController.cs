using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MastiPatshalaAPI.DTOs.Children;
using MastiPatshalaAPI.Models.Enums;
using MastiPatshalaAPI.Services.Interfaces;

namespace MastiPatshalaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = nameof(UserRole.Parent))]
public class ChildrenController : ControllerBase
{
    private readonly IChildService _childService;

    public ChildrenController(IChildService childService)
    {
        _childService = childService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var children = await _childService.GetAllAsync();
        return Ok(children);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var child = await _childService.GetByIdAsync(id);
        return child is null ? NotFound() : Ok(child);
    }

    [HttpGet("by-parent/{parentId:int}")]
    public async Task<IActionResult> GetByParent(int parentId)
    {
        var children = await _childService.GetByParentIdAsync(parentId);
        return Ok(children);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateChildDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var created = await _childService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateChildDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var updated = await _childService.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _childService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}

