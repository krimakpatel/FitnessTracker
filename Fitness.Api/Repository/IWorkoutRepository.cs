using Fitness.Api.Models;

namespace Fitness.Api.Repository;

public interface IWorkoutRepository : IGenericRepository<Workout>
{
    Task<IEnumerable<Workout>> GetByTypeAsync(string type);
}
