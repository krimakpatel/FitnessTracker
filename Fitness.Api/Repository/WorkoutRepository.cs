using Fitness.Api.Data;
using Fitness.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Fitness.Api.Repository;

public class WorkoutRepository : GenericRepository<Workout>, IWorkoutRepository
{
    public WorkoutRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Workout>> GetByTypeAsync(string type)
    {
        return await _dbSet
            .Where(w => w.Type == type)
            .ToListAsync();
    }
}
