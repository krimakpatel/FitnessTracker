using Fitness.Api.Models;
using Fitness.Api.Repository;

namespace Fitness.Api.Services;

public class WorkoutService : IWorkoutService
{
    private readonly IWorkoutRepository _workoutRepository;

    public WorkoutService(IWorkoutRepository workoutRepository)
    {
        _workoutRepository = workoutRepository;
    }

    public async Task<IEnumerable<Workout>> GetAllAsync()
        => await _workoutRepository.GetAllAsync();

    public async Task<Workout?> GetByIdAsync(int id)
        => await _workoutRepository.GetByIdAsync(id);

    public async Task AddAsync(Workout workout)
    {
        await _workoutRepository.AddAsync(workout);
        await _workoutRepository.SaveChangesAsync();
    }
}
