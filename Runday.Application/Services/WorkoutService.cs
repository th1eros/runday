using Runday.Application.DTOs;
using Runday.Application.Interfaces;
using Runday.Domain.Entities;
using Runday.Domain.Exceptions;

namespace Runday.Application.Services;

public class WorkoutService(IWorkoutRepository repository) : IWorkoutService
{
    public async Task<IEnumerable<WorkoutDto>> GetWorkoutsByUserIdAsync(Guid userId)
    {
        var workouts = await repository.GetByUserIdAsync(userId);
        return workouts.Select(w => new WorkoutDto(w.Id, w.UserId, w.Name, w.Date, w.PlannedDistanceKm, w.PlannedDuration, w.Status));
    }

    public async Task<WorkoutDto?> GetWorkoutByIdAsync(Guid id)
    {
        var workout = await repository.GetByIdAsync(id);
        return workout == null ? null : new WorkoutDto(workout.Id, workout.UserId, workout.Name, workout.Date, workout.PlannedDistanceKm, workout.PlannedDuration, workout.Status);
    }

    public async Task<WorkoutDto> CreateWorkoutAsync(CreateWorkoutDto dto)
    {
        var workout = new Workout { Id = Guid.NewGuid(), UserId = dto.UserId, Name = dto.Name, Date = dto.Date, PlannedDistanceKm = dto.PlannedDistanceKm, PlannedDuration = dto.PlannedDuration, Status = "Planned", IsDeleted = false };
        await repository.AddAsync(workout);
        return new WorkoutDto(workout.Id, workout.UserId, workout.Name, workout.Date, workout.PlannedDistanceKm, workout.PlannedDuration, workout.Status);
    }

    public async Task<WorkoutDto> GetByIdAsync(Guid id)
    {
        var workout = await repository.GetByIdAsync(id) ?? throw new NotFoundException("Treino não encontrado.");
        return new WorkoutDto(workout.Id, workout.UserId, workout.Name, workout.Date, workout.PlannedDistanceKm, workout.PlannedDuration, workout.Status);
    }

    public async Task<bool> UpdateWorkoutAsync(Guid id, UpdateWorkoutDto dto)
    {
        var workout = await repository.GetByIdAsync(id);
        if (workout == null) return false;

        workout.Name = dto.Name;
        workout.Date = dto.Date;
        workout.PlannedDistanceKm = dto.PlannedDistanceKm;
        workout.PlannedDuration = dto.PlannedDuration;

        await repository.UpdateAsync(workout);
        return true;
    }

    public async Task<bool> DeleteWorkoutAsync(Guid id)
    {
        var workout = await repository.GetByIdAsync(id);
        if (workout == null) return false;

        workout.IsDeleted = true;
        await repository.UpdateAsync(workout);
        return true;
    }
}