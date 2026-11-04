using Runday.Application.DTOs;

namespace Runday.Application.Interfaces;

public interface IWorkoutService {
    Task<IEnumerable<WorkoutDto>> GetWorkoutsByUserIdAsync(Guid userId);
    Task<WorkoutDto> CreateWorkoutAsync(CreateWorkoutDto dto);
}