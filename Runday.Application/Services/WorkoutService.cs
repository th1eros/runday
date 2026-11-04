using Runday.Application.DTOs;
using Runday.Application.Interfaces;
using Runday.Domain.Entities;

namespace Runday.Application.Services;

public class WorkoutService : IWorkoutService {
    private readonly IWorkoutRepository _repository;

    public WorkoutService(IWorkoutRepository repository) {
        _repository = repository;
    }

    public async Task<IEnumerable<WorkoutDto>> GetWorkoutsByUserIdAsync(Guid userId) {
        var workouts = await _repository.GetAllByUserIdAsync(userId);
        return workouts.Select(w => new WorkoutDto(
            w.Id,
            w.UserId,
            w.Name,
            w.Date,
            w.PlannedDistanceKm,
            w.PlannedDuration,
            w.Status
        ));
    }

    public async Task<WorkoutDto> CreateWorkoutAsync(CreateWorkoutDto dto) {
        var workout = new Workout {
            Id = Guid.NewGuid(),
            UserId = dto.UserId,
            Name = dto.Name,
            Date = dto.Date,
            PlannedDistanceKm = dto.PlannedDistanceKm,
            PlannedDuration = dto.PlannedDuration,
            Status = "Pending"
        };

        await _repository.AddAsync(workout);
        await _repository.SaveChangesAsync();

        return new WorkoutDto(
            workout.Id,
            workout.UserId,
            workout.Name,
            workout.Date,
            workout.PlannedDistanceKm,
            workout.PlannedDuration,
            workout.Status
        );
    }
}