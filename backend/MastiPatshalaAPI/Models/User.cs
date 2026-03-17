using MastiPatshalaAPI.Models.Base;
using MastiPatshalaAPI.Models.Enums;

namespace MastiPatshalaAPI.Models;

public class User : BaseEntity
{
    public string Email { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public UserRole Role { get; set; }
}

