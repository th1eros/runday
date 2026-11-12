using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Runday.Domain.Entities;
using Runday.Infrastructure.Persistence;
using Xunit;

namespace Runday.Infrastructure.Tests.Persistence;

public class WorkoutRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<RundayDbContext> _options;
    private readonly RundayDbContext _context;
    private readonly WorkoutRepository _repository;

    public WorkoutRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        _options = new DbContextOptionsBuilder<RundayDbContext>().UseSqlite(_connection).Options;
        _context = new RundayDbContext(_options);
        _context.Database.EnsureCreated();
        _repository = new WorkoutRepository(_context);
    }

    [Fact]
    public async Task AddAsync_Should_Persist_Workout()
    {
        var workout = new Workout { Id = Guid.NewGuid(), Name = "Corrida", Status = "Planned" };
        
        await _repository.AddAsync(workout);

        var stored = await _context.Workouts.FindAsync(workout.Id);
        Assert.NotNull(stored);
        Assert.Equal("Corrida", stored.Name);
    }

    [Fact]
    public async Task GetByIdAsync_Should_Return_Workout()
    {
        var workout = new Workout { Id = Guid.NewGuid(), Name = "Intervalado", Status = "Planned" };
        _context.Workouts.Add(workout);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(workout.Id);

        Assert.NotNull(result);
        Assert.Equal("Intervalado", result.Name);
    }
    
    [Fact]
    public async Task GetByUserIdAsync_Should_Return_Workouts()
    {
        var userId = Guid.NewGuid();
        var workout = new Workout { Id = Guid.NewGuid(), UserId = userId, Name = "Treino A", Status = "Planned" };
        _context.Workouts.Add(workout);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByUserIdAsync(userId);

        Assert.Single(result);
        Assert.Equal("Treino A", result.First().Name);
    }

    [Fact]
    public async Task UpdateAsync_Should_Modify_Workout()
    {
        var workout = new Workout { Id = Guid.NewGuid(), Name = "Antigo", Status = "Planned" };
        _context.Workouts.Add(workout);
        await _context.SaveChangesAsync();

        workout.Name = "Atualizado";
        await _repository.UpdateAsync(workout);

        var result = await _context.Workouts.FindAsync(workout.Id);
        Assert.Equal("Atualizado", result?.Name);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}