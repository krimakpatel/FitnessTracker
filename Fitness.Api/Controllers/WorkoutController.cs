using Fitness.Api.Models;
using Fitness.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Fitness.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkoutController : ControllerBase
{
    private readonly IWorkoutService _workoutService;

    public WorkoutController(IWorkoutService workoutService)
    {
        _workoutService = workoutService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var workouts = await _workoutService.GetAllAsync();
        return Ok(workouts);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Workout workout)
    {
        await _workoutService.AddAsync(workout);
        return Ok(workout);
    }
}
