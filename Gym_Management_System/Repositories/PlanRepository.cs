
using Gym_Management_System.Contexts;
using Gym_Management_System.Entities;
using Gym_Management_System.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management_System.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            this._dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync( CancellationToken cancellationToken = default)
        {
            var plans = await _dbContext.Plans.AsNoTracking().ToListAsync(cancellationToken);

            return plans;
        }
    }
}
