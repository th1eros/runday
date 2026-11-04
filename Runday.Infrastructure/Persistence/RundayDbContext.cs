using Microsoft.EntityFrameworkCore;
using Runday.Domain.Entities;

namespace Runday.Infrastructure.Persistence;

public class RundayDbContext : DbContext {
    public DbSet<Workout> Workouts => Set<Workout>();
    public DbSet<WorkoutSession> WorkoutSessions => Set<WorkoutSession>();
    public DbSet<RunnerProfile> RunnerProfiles => Set<RunnerProfile>();
    public DbSet<TrainingGoal> TrainingGoals => Set<TrainingGoal>();
    public DbSet<PersonalRecord> PersonalRecords => Set<PersonalRecord>();
    public DbSet<Route> Routes => Set<Route>();

    public RundayDbContext(DbContextOptions<RundayDbContext> options) : base(options) { }
}