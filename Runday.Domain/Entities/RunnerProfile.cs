namespace Runday.Domain.Entities;

public class RunnerProfile {
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public double WeightKg { get; set; }
    public double HeightCm { get; set; }
    public int MaxHeartRate { get; set; }
}