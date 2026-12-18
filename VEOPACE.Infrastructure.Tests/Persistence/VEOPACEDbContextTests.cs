
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using VEOPACE.Domain.Entities;
using VEOPACE.Infrastructure.Persistence;
using Xunit;

namespace VEOPACE.Infrastructure.Tests.Data;

public class VEOPACEDbContextTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<VEOPACEDbContext> _options;

    public VEOPACEDbContextTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _options = new DbContextOptionsBuilder<VEOPACEDbContext>()
            .UseSqlite(_connection)
            .Options;

        using var context = new VEOPACEDbContext(_options);
        context.Database.EnsureCreated();
    }

    [Fact]
    public async Task CanConnectAndSaveWorkout()
    {
        using var context = new VEOPACEDbContext(_options);

        // Primeiro, cria e salva o usuário.
        var user = new User(
            "Usuário de Teste",
            $"teste-{Guid.NewGuid()}@VEOPACE.test",
            "hash-de-teste"
        );

        context.Users.Add(user);
        await context.SaveChangesAsync();

        // Depois, cria o treino associado ao usuário existente.
        var workout = new Workout
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Name = "Teste",
            Status = "Planned"
        };

        context.Workouts.Add(workout);
        await context.SaveChangesAsync();

        var result = await context.Workouts.FindAsync(workout.Id);

        Assert.NotNull(result);
        Assert.Equal("Teste", result.Name);
        Assert.Equal(user.Id, result.UserId);
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}
