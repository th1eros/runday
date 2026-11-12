using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Runday.Api.Tests.Controllers;

public class WorkoutsControllerTests(CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetWorkouts_ByUserId_Should_Return_Success()
    {
        var userId = Guid.NewGuid();
        var response = await _client.GetAsync($"/api/workouts/user/{userId}");
        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task GetWorkoutById_Should_Return_NotFound_When_Not_Exists()
    {
        var id = Guid.NewGuid();
        var response = await _client.GetAsync($"/api/workouts/details/{id}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateWorkout_Should_Return_Created()
    {
        var command = new 
        { 
            UserId = Guid.NewGuid(), 
            Name = "Treinamento de Corrida", 
            Date = DateTime.UtcNow.AddDays(1), 
            PlannedDistanceKm = 5.0, 
            PlannedDuration = TimeSpan.FromMinutes(30) 
        };
        var response = await _client.PostAsJsonAsync("/api/workouts", command);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreateWorkout_Should_Return_BadRequest_When_Data_Is_Invalid()
    {
        var invalidCommand = (object)null!;
        var response = await _client.PostAsJsonAsync("/api/workouts", invalidCommand);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateWorkout_Should_Return_NotFound_When_Not_Exists()
    {
        var id = Guid.NewGuid();
        var command = new 
        { 
            Name = "Treinamento Atualizado", 
            Date = DateTime.UtcNow.AddDays(1), 
            PlannedDistanceKm = 10.0, 
            PlannedDuration = TimeSpan.FromMinutes(60) 
        };
        var response = await _client.PutAsJsonAsync($"/api/workouts/{id}", command);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteWorkout_Should_Return_NotFound_When_Not_Exists()
    {
        var id = Guid.NewGuid();
        var response = await _client.DeleteAsync($"/api/workouts/{id}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    [Fact]
    public async Task CreateWorkout_Should_Return_BadRequest_When_Name_Is_Empty()
    {
        var command = new { UserId = Guid.NewGuid(), Name = "", Date = DateTime.UtcNow.AddDays(1), PlannedDistanceKm = 5.0, PlannedDuration = TimeSpan.FromMinutes(30) };
        var response = await _client.PostAsJsonAsync("/api/workouts", command);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
    [Fact]
    public async Task CreateWorkout_Should_Return_BadRequest_When_Date_Is_In_The_Past()
    {
        var command = new { UserId = Guid.NewGuid(), Name = "Treino Passado", Date = DateTime.UtcNow.AddDays(-1), PlannedDistanceKm = 5.0, PlannedDuration = TimeSpan.FromMinutes(30) };
        var response = await _client.PostAsJsonAsync("/api/workouts", command);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateWorkout_Should_Return_BadRequest_When_Distance_Is_Zero_Or_Negative()
    {
        var command = new { UserId = Guid.NewGuid(), Name = "Treino Inválido", Date = DateTime.UtcNow.AddDays(1), PlannedDistanceKm = 0.0, PlannedDuration = TimeSpan.FromMinutes(30) };
        var response = await _client.PostAsJsonAsync("/api/workouts", command);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}