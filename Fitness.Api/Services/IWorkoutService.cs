using Fitness.Api.Models;

namespace Fitness.Api.Services
{
    public interface IWorkoutService
    {
        Task<IEnumerable<Workout>> GetAllAsync();
        Task<Workout?> GetByIdAsync(int id);
        Task AddAsync(Workout workout);
    }
}
