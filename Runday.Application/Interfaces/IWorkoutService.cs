using Runday.Application.DTOs;

namespace Runday.Application.Interfaces;

public interface IWorkoutService
{
    Task<IEnumerable<WorkoutDto>> GetWorkoutsByUserIdAsync(Guid userId);
    Task<WorkoutDto?> GetWorkoutByIdAsync(Guid id);
    Task<WorkoutDto> CreateWorkoutAsync(CreateWorkoutDto dto);
    Task<bool> UpdateWorkoutAsync(Guid id, UpdateWorkoutDto dto);
    Task<bool> DeleteWorkoutAsync(Guid id);
}