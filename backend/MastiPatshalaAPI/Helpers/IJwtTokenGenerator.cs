using MastiPatshalaAPI.Models;

namespace MastiPatshalaAPI.Helpers;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user, Guid? childId = null);
}

