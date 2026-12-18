using Microsoft.EntityFrameworkCore;
using VEOPACE.Domain.Entities;
using VEOPACE.Domain.Interfaces;

namespace VEOPACE.Infrastructure.Persistence;

public class UserRepository : IUserRepository
{
    private readonly VEOPACEDbContext _context;

    public UserRepository(VEOPACEDbContext context) => _context = context;

    public async Task<User?> GetByEmailAsync(string email) =>
        await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }
}