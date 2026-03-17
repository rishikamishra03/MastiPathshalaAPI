using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MastiPatshalaAPI.DTOs.Children;
using MastiPatshalaAPI.Models;
using MastiPatshalaAPI.Repositories.Interfaces;
using MastiPatshalaAPI.Services.Interfaces;

namespace MastiPatshalaAPI.Services.Implementations;

public class ChildService : IChildService
{
    private readonly IChildRepository _childRepository;

    public ChildService(IChildRepository childRepository)
    {
        _childRepository = childRepository;
    }

    public async Task<IEnumerable<ChildDto>> GetAllAsync()
    {
        var children = await _childRepository.GetAllAsync();
        return children.Select(MapToDto);
    }

    public async Task<ChildDto?> GetByIdAsync(Guid id)
    {
        var child = await _childRepository.GetByIdAsync(id);
        return child == null ? null : MapToDto(child);
    }

    public async Task<IEnumerable<ChildDto>> GetByParentIdAsync(int parentId)
    {
        var children = await _childRepository.GetByParentIdAsync(parentId);
        return children.Select(MapToDto);
    }

    public async Task<ChildDto?> GetByUserIdAsync(int userId)
    {
        var child = await _childRepository.GetByUserIdAsync(userId);
        return child == null ? null : MapToDto(child);
    }

    public async Task<ChildDto> CreateAsync(CreateChildDto dto)
    {
        var child = new Child
        {
            ParentId = dto.ParentId,
            Nickname = dto.Nickname,
            DateOfBirth = dto.DateOfBirth,
            AvatarUrl = dto.AvatarUrl,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _childRepository.AddAsync(child);
        await _childRepository.SaveChangesAsync();

        return MapToDto(child);
    }

    public async Task<ChildDto?> UpdateAsync(Guid id, UpdateChildDto dto)
    {
        var child = await _childRepository.GetByIdAsync(id);
        if (child == null) return null;

        child.Nickname = dto.Nickname;
        child.DateOfBirth = dto.DateOfBirth;
        child.AvatarUrl = dto.AvatarUrl;
        child.UpdatedAt = DateTime.UtcNow;

        _childRepository.Update(child);
        await _childRepository.SaveChangesAsync();

        return MapToDto(child);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var child = await _childRepository.GetByIdAsync(id);
        if (child == null) return false;

        _childRepository.Remove(child);
        await _childRepository.SaveChangesAsync();
        return true;
    }

    private static ChildDto MapToDto(Child child) =>
        new()
        {
            Id = child.Id,
            ParentId = child.ParentId,
            Nickname = child.Nickname,
            DateOfBirth = child.DateOfBirth,
            AvatarUrl = child.AvatarUrl
        };
}

