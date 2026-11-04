using Runday.Domain.Entities;

namespace Runday.Application.Interfaces;

public interface IWorkoutRepository {
    Task<IEnumerable<Workout>> GetAllByUserIdAsync(Guid userId);
    Task<Workout?> GetByIdAsync(Guid id);
    Task AddAsync(Workout workout);
    Task SaveChangesAsync();
}