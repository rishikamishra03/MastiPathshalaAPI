namespace MastiPatshalaAPI.DTOs.Auth;

public class AuthResponseDto
{
    public string Token { get; set; } = default!;
    public int UserId { get; set; }
    public string Role { get; set; } = default!;
    public Guid? ChildId { get; set; }
}

