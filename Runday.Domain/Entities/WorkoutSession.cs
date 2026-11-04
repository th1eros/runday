namespace Runday.Domain.Entities;

public class WorkoutSession {
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid WorkoutId { get; set; }
    public double ActualDistanceKm { get; set; }
    public TimeSpan ActualDuration { get; set; }
    public double AveragePaceMinKm { get; set; }
    public DateTime FinishedAt { get; set; } = DateTime.UtcNow;
}