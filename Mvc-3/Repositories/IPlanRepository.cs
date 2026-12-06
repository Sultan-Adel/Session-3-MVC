using Mvc_3.entites;

namespace Mvc_3.Repositories
{
    public interface IPlanRepository
    {
        Task<IEnumerable<plan>> GetAllPlansAsync(CancellationToken cancellationToken = default);

        Task<plan?> GetPlanByIdAsync(int id, CancellationToken cancellationToken = default);
    }
}
