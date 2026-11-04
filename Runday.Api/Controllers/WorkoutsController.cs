using Microsoft.AspNetCore.Mvc;
using Runday.Application.DTOs;
using Runday.Application.Interfaces;

namespace Runday.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkoutsController : ControllerBase {
    private readonly IWorkoutService _workoutService;

    public WorkoutsController(IWorkoutService workoutService) {
        _workoutService = workoutService;
    }

    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> GetByUserId(Guid userId) {
        var workouts = await _workoutService.GetWorkoutsByUserIdAsync(userId);
        return Ok(workouts);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateWorkoutDto dto) {
        var created = await _workoutService.CreateWorkoutAsync(dto);
        return CreatedAtAction(nameof(GetByUserId), new { userId = created.UserId }, created);
    }
}