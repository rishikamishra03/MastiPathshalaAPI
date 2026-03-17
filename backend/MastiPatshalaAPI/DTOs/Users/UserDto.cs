namespace MastiPatshalaAPI.DTOs.Users;

public class UserDto
{
    public int Id { get; set; }
    public string Email { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Role { get; set; } = default!;
}

