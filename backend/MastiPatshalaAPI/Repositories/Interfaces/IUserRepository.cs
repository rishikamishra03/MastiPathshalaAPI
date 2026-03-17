using MastiPatshalaAPI.Models;

namespace MastiPatshalaAPI.Repositories.Interfaces;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
}

