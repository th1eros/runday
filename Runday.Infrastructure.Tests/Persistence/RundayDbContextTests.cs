using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Runday.Domain.Entities;
using Runday.Infrastructure.Persistence; 
using Xunit;

namespace Runday.Infrastructure.Tests.Data;

public class RundayDbContextTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<RundayDbContext> _options;

    public RundayDbContextTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        _options = new DbContextOptionsBuilder<RundayDbContext>()
            .UseSqlite(_connection)
            .Options;

        using var context = new RundayDbContext(_options);
        context.Database.EnsureCreated();
    }

    [Fact]
    public async Task CanConnectAndSaveWorkout()
    {
        using var context = new RundayDbContext(_options);
        var workout = new Workout { Id = Guid.NewGuid(), Name = "Teste", Status = "Planned" };
        
        context.Workouts.Add(workout);
        await context.SaveChangesAsync();

        var result = await context.Workouts.FindAsync(workout.Id);
        Assert.NotNull(result);
        Assert.Equal("Teste", result.Name);
    }

    public void Dispose() => _connection.Dispose();
}