namespace VEOPACE.Application.DTOs;

public record CreateWorkoutDto(
    Guid UserId,
    string Name,
    DateTime Date,
    double PlannedDistanceKm,
    TimeSpan PlannedDuration
);