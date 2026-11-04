namespace Runday.Application.DTOs;

public record WorkoutDto(
    Guid Id,
    Guid UserId,
    string Name,
    DateTime Date,
    double PlannedDistanceKm,
    TimeSpan PlannedDuration,
    string Status
);