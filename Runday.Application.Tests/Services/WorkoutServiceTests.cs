using Moq;
using Runday.Application.DTOs;
using Runday.Application.Interfaces;
using Runday.Application.Services;
using Runday.Domain.Entities;
using Xunit;

namespace Runday.Application.Tests.Services;

public class WorkoutServiceTests
{
    private readonly Mock<IWorkoutRepository> _repoMock = new();
    private readonly WorkoutService _service;

    public WorkoutServiceTests()
    {
        _service = new WorkoutService(_repoMock.Object);
    }

    [Fact]
    public async Task CreateWorkoutAsync_Should_Call_Repository()
    {
        var dto = new CreateWorkoutDto(Guid.NewGuid(), "Corrida", DateTime.UtcNow, 5.0, TimeSpan.FromMinutes(30));
        await _service.CreateWorkoutAsync(dto);
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Workout>()), Times.Once());
    }

    [Fact]
    public async Task GetWorkoutByIdAsync_Should_Return_Workout()
    {
        var id = Guid.NewGuid();
        var workout = new Workout { Id = id, Name = "Intervalado", Status = "Planned" };
        _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(workout);

        var result = await _service.GetWorkoutByIdAsync(id);

        Assert.NotNull(result);
        Assert.Equal("Intervalado", result.Name);
    }

    [Fact]
    public async Task GetWorkoutsByUserIdAsync_Should_Return_Workouts()
    {
        var userId = Guid.NewGuid();
        var workouts = new List<Workout> { new() { Id = Guid.NewGuid(), UserId = userId, Name = "Treino A" } };
        _repoMock.Setup(r => r.GetByUserIdAsync(userId)).ReturnsAsync(workouts);

        var result = await _service.GetWorkoutsByUserIdAsync(userId);

        Assert.Single(result);
    }

    [Fact]
    public async Task UpdateWorkoutAsync_Should_Modify_Workout()
    {
        var id = Guid.NewGuid();
        var workout = new Workout { Id = id, Name = "Antigo", Status = "Planned" };
        _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(workout);

        var dto = new UpdateWorkoutDto("Atualizado", DateTime.UtcNow, 10.0, TimeSpan.FromMinutes(50));
        var result = await _service.UpdateWorkoutAsync(id, dto);

        Assert.True(result);
        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Workout>()), Times.Once());
    }

    [Fact]
    public async Task DeleteWorkoutAsync_Should_Soft_Delete_Workout()
    {
        var id = Guid.NewGuid();
        var workout = new Workout { Id = id, Name = "Ativo", Status = "Planned", IsDeleted = false };
        _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(workout);

        var result = await _service.DeleteWorkoutAsync(id);

        Assert.True(result);
        Assert.True(workout.IsDeleted);
        _repoMock.Verify(r => r.UpdateAsync(workout), Times.Once());
    }
}