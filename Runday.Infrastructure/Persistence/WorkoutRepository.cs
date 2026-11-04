using Microsoft.EntityFrameworkCore;
using Runday.Application.Interfaces;
using Runday.Domain.Entities;

namespace Runday.Infrastructure.Persistence;

public class WorkoutRepository : IWorkoutRepository {
    private readonly RundayDbContext _context;

    public WorkoutRepository(RundayDbContext context) {
        _context = context;
    }

    public async Task<IEnumerable<Workout>> GetAllByUserIdAsync(Guid userId) =>
        await _context.Workouts.Where(w => w.UserId == userId).ToListAsync();

    public async Task<Workout?> GetByIdAsync(Guid id) =>
        await _context.Workouts.FindAsync(id);

    public async Task AddAsync(Workout workout) =>
        await _context.Workouts.AddAsync(workout);

    public async Task SaveChangesAsync() =>
        await _context.SaveChangesAsync();
}