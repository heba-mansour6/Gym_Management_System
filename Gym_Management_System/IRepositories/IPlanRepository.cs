using Gym_Management_System.Entities;

namespace Gym_Management_System.IRepositories
{
    public interface IPlanRepository
    {
        public Task<IEnumerable<Plan>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
