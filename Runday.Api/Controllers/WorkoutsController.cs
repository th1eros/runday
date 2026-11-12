using Microsoft.AspNetCore.Mvc;
using Runday.Application.DTOs;
using Runday.Application.Interfaces;

namespace Runday.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkoutsController(IWorkoutService workoutService) : ControllerBase
{
    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetByUserId(Guid userId)
    {
        var workouts = await workoutService.GetWorkoutsByUserIdAsync(userId);
        return Ok(workouts);
    }

    [HttpGet("details/{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var workout = await workoutService.GetWorkoutByIdAsync(id);
        if (workout == null) return NotFound();
        return Ok(workout);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateWorkoutDto dto)
    {
        var createdWorkout = await workoutService.CreateWorkoutAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = createdWorkout.Id }, createdWorkout);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateWorkoutDto dto)
    {
        var success = await workoutService.UpdateWorkoutAsync(id, dto);
        if (!success) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var success = await workoutService.DeleteWorkoutAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }
}