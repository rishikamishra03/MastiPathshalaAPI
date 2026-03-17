using MastiPatshalaAPI.DTOs.Auth;
using MastiPatshalaAPI.Helpers;
using MastiPatshalaAPI.Models;
using MastiPatshalaAPI.Repositories.Interfaces;
using MastiPatshalaAPI.Services.Interfaces;

namespace MastiPatshalaAPI.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IChildRepository _childRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IPasswordHasher _passwordHasher;

    public AuthService(
        IUserRepository userRepository,
        IChildRepository childRepository,
        IJwtTokenGenerator jwtTokenGenerator,
        IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _childRepository = childRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
        _passwordHasher = passwordHasher;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto loginRequest)
    {
        var user = await _userRepository.GetByEmailAsync(loginRequest.Email);
        if (user == null || !_passwordHasher.Verify(loginRequest.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        Guid? childId = null;
        if (user.Role == MastiPatshalaAPI.Models.Enums.UserRole.Child)
        {
            var child = await _childRepository.GetByUserIdAsync(user.Id);
            childId = child?.Id;
        }

        var token = _jwtTokenGenerator.GenerateToken(user, childId);
        return new AuthResponseDto
        {
            Token = token,
            UserId = user.Id,
            Role = user.Role.ToString(),
            ChildId = childId
        };
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto registerRequest)
    {
        var existing = await _userRepository.GetByEmailAsync(registerRequest.Email);
        if (existing != null)
        {
            throw new InvalidOperationException("Email already registered.");
        }

        var user = new User
        {
            Email = registerRequest.Email,
            FullName = registerRequest.FullName,
            PasswordHash = _passwordHasher.Hash(registerRequest.Password),
            Role = registerRequest.Role
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        Guid? childId = null;
        if (user.Role == MastiPatshalaAPI.Models.Enums.UserRole.Child)
        {
            var child = new Child
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                ParentId = 0, // Should be assigned by parent usually, but for direct reg we leave as 0 or handle
                Nickname = user.FullName,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await _childRepository.AddAsync(child);
            await _childRepository.SaveChangesAsync();
            childId = child.Id;
        }

        var token = _jwtTokenGenerator.GenerateToken(user, childId);
        return new AuthResponseDto
        {
            Token = token,
            UserId = user.Id,
            Role = user.Role.ToString(),
            ChildId = childId
        };
    }
}

