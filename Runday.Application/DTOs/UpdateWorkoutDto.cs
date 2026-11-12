namespace Runday.Application.DTOs;

public record UpdateWorkoutDto(
    string Name,
    DateTime Date,
    double PlannedDistanceKm,
    TimeSpan PlannedDuration
);