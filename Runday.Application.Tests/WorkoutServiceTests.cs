using Moq;
using Xunit;
using Runday.Application.Interfaces;
using Runday.Application.Services;
using Runday.Application.DTOs;
using Runday.Domain.Entities;
using Runday.Domain.Exceptions;

namespace Runday.Application.Tests;

public class WorkoutServiceTests {
    private readonly Mock<IWorkoutRepository> _repoMock = new();
    private readonly WorkoutService _service;

    public WorkoutServiceTests() => _service = new(_repoMock.Object);

    [Fact]
    public async Task GetWorkoutByIdAsync_ThrowsNotFoundException_WhenWorkoutDoesNotExist() {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Workout?)null);
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetWorkoutByIdAsync_ReturnsWorkoutDto_WhenWorkoutExists() {
        var workoutId = Guid.NewGuid();
        var workout = new Workout { Id = workoutId, Name = "Corrida", Status = "Planned" };
        
        _repoMock.Setup(r => r.GetByIdAsync(workoutId)).ReturnsAsync(workout);

        var result = await _service.GetWorkoutByIdAsync(workoutId);

        Assert.NotNull(result);
        Assert.Equal(workoutId, result.Id);
        Assert.Equal("Corrida", result.Name);
    }

    [Fact]
    public async Task CreateWorkoutAsync_SavesAndReturnsWorkoutDto() {
        var dto = new CreateWorkoutDto(Guid.NewGuid(), "Treino Intervalado", DateTime.UtcNow, 10, TimeSpan.FromMinutes(50));
        
        _repoMock.Setup(r => r.AddAsync(It.IsAny<Workout>())).Returns(Task.CompletedTask);

        var result = await _service.CreateWorkoutAsync(dto);

        Assert.NotNull(result);
        Assert.Equal(dto.Name, result.Name);
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Workout>()), Times.Once);
    }

    [Fact]
    public async Task UpdateWorkoutAsync_ReturnsTrue_WhenWorkoutExists() {
        var workoutId = Guid.NewGuid();
        var workout = new Workout { Id = workoutId, Name = "Antigo" };
        var dto = new UpdateWorkoutDto("Novo Nome", DateTime.UtcNow, 8, TimeSpan.FromMinutes(40));

        _repoMock.Setup(r => r.GetByIdAsync(workoutId)).ReturnsAsync(workout);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Workout>())).Returns(Task.CompletedTask);

        var result = await _service.UpdateWorkoutAsync(workoutId, dto);

        Assert.True(result);
        Assert.Equal("Novo Nome", workout.Name);
        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Workout>()), Times.Once);
    }
    [Fact]
    public async Task DeleteWorkoutAsync_ReturnsTrue_WhenWorkoutExists() {
        var workoutId = Guid.NewGuid();
        var workout = new Workout { Id = workoutId, IsDeleted = false };

        _repoMock.Setup(r => r.GetByIdAsync(workoutId)).ReturnsAsync(workout);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Workout>())).Returns(Task.CompletedTask);

        var result = await _service.DeleteWorkoutAsync(workoutId);

        Assert.True(result);
        Assert.True(workout.IsDeleted);
        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Workout>()), Times.Once);
    }
    [Fact]
    public async Task DeleteWorkoutAsync_ReturnsFalse_WhenWorkoutDoesNotExist() {
        var workoutId = Guid.NewGuid();
        _repoMock.Setup(r => r.GetByIdAsync(workoutId)).ReturnsAsync((Workout?)null);

        var result = await _service.DeleteWorkoutAsync(workoutId);

        Assert.False(result);
        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Workout>()), Times.Never);
    }
}