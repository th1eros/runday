using Runday.Domain.Entities;

namespace Runday.Application.Interfaces;

public interface IWorkoutRepository
{
    Task<Workout?> GetByIdAsync(Guid id);
    Task<IEnumerable<Workout>> GetByUserIdAsync(Guid userId);
    Task AddAsync(Workout workout);
    Task UpdateAsync(Workout workout); 
}