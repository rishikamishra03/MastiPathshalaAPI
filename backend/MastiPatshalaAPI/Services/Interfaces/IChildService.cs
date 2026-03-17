using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MastiPatshalaAPI.DTOs.Children;

namespace MastiPatshalaAPI.Services.Interfaces;

public interface IChildService
{
    Task<IEnumerable<ChildDto>> GetAllAsync();
    Task<ChildDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<ChildDto>> GetByParentIdAsync(int parentId);
    Task<ChildDto?> GetByUserIdAsync(int userId);
    Task<ChildDto> CreateAsync(CreateChildDto dto);
    Task<ChildDto?> UpdateAsync(Guid id, UpdateChildDto dto);
    Task<bool> DeleteAsync(Guid id);
}

