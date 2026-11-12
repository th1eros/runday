using Microsoft.EntityFrameworkCore;
using Runday.Application.Interfaces;
using Runday.Domain.Entities;

namespace Runday.Infrastructure.Persistence;

public class WorkoutRepository(RundayDbContext context) : IWorkoutRepository
{
    public async Task<Workout?> GetByIdAsync(Guid id) => await context.Workouts.FirstOrDefaultAsync(w => w.Id == id && !w.IsDeleted);

    public async Task<IEnumerable<Workout>> GetByUserIdAsync(Guid userId) => await context.Workouts.Where(w => w.UserId == userId && !w.IsDeleted).ToListAsync();

    public async Task AddAsync(Workout workout)
    {
        await context.Workouts.AddAsync(workout);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Workout workout)
    {
        context.Workouts.Update(workout);
        await context.SaveChangesAsync();
    }
}