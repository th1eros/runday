using Microsoft.EntityFrameworkCore;
using VEOPACE.Domain.Entities;

namespace VEOPACE.Infrastructure.Persistence;

public class VEOPACEDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Workout> Workouts => Set<Workout>();
    public DbSet<WorkoutSession> WorkoutSessions => Set<WorkoutSession>();
    public DbSet<RunnerProfile> RunnerProfiles => Set<RunnerProfile>();
    public DbSet<Vo2MaxRecord> Vo2MaxRecords => Set<Vo2MaxRecord>();
    public DbSet<TrainingGoal> TrainingGoals => Set<TrainingGoal>();
    public DbSet<PersonalRecord> PersonalRecords => Set<PersonalRecord>();
    public DbSet<Route> Routes => Set<Route>();

    public VEOPACEDbContext(DbContextOptions<VEOPACEDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Workout>()
            .HasMany(workout => workout.Sessions)
            .WithOne(session => session.Workout)
            .HasForeignKey(session => session.WorkoutId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Workout>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(workout => workout.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RunnerProfile>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(profile => profile.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RunnerProfile>()
            .HasIndex(profile => profile.UserId)
            .IsUnique();

        modelBuilder.Entity<RunnerProfile>()
            .HasMany(profile => profile.Vo2History)
            .WithOne(record => record.RunnerProfile)
            .HasForeignKey(record => record.RunnerProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Vo2MaxRecord>()
            .HasOne(record => record.WorkoutSession)
            .WithMany()
            .HasForeignKey(record => record.WorkoutSessionId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Vo2MaxRecord>()
            .HasIndex(record => record.WorkoutSessionId)
            .IsUnique();

        modelBuilder.Entity<TrainingGoal>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(goal => goal.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PersonalRecord>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(record => record.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Route>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(route => route.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkoutSession>()
            .HasOne(session => session.Route)
            .WithOne()
            .HasForeignKey<Route>(route => route.WorkoutSessionId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Route>()
            .HasIndex(route => route.WorkoutSessionId)
            .IsUnique()
            .HasFilter("\"WorkoutSessionId\" IS NOT NULL");
    }
}