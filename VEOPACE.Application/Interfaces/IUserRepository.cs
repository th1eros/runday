using VEOPACE.Domain.Entities;

namespace VEOPACE.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task AddAsync(User user);
}