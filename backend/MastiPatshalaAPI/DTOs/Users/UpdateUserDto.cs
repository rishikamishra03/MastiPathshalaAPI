using MastiPatshalaAPI.Models.Enums;

namespace MastiPatshalaAPI.DTOs.Users;

public class UpdateUserDto
{
    public string FullName { get; set; } = default!;
    public UserRole Role { get; set; }
}

