using MastiPatshalaAPI.Models.Enums;

namespace MastiPatshalaAPI.DTOs.Users;

public class CreateUserDto
{
    public string Email { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Password { get; set; } = default!;
    public UserRole Role { get; set; }
}

