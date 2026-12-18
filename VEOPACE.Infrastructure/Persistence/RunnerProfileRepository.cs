using Microsoft.EntityFrameworkCore;
using VEOPACE.Application.Interfaces;
using VEOPACE.Domain.Entities;

namespace VEOPACE.Infrastructure.Persistence;

public class RunnerProfileRepository(
    VEOPACEDbContext context
) : IRunnerProfileRepository
{
    public async Task<RunnerProfile?> GetByUserIdAsync(Guid userId)
    {
        return await context.RunnerProfiles
            .Include(profile => profile.Vo2History)
            .FirstOrDefaultAsync(profile => profile.UserId == userId);
    }

    public async Task<string?> GetUserNameByIdAsync(Guid userId)
    {
        return await context.Users
            .AsNoTracking()
            .Where(user => user.Id == userId)
            .Select(user => user.Name)
            .FirstOrDefaultAsync();
    }

    public async Task AddAsync(RunnerProfile profile)
    {
        await context.RunnerProfiles.AddAsync(profile);
        await context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}