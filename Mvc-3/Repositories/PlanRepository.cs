using Microsoft.EntityFrameworkCore;
using Mvc_3.context;
using Mvc_3.entites;

namespace Mvc_3.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly gymdbcontext _dbcontext;

        public PlanRepository(gymdbcontext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<IEnumerable<plan>> GetAllPlansAsync(CancellationToken cancellationToken = default)
        {
            return await _dbcontext.plans
                                   .AsNoTracking()
                                   .ToListAsync(cancellationToken);
        }

        public async Task<plan?> GetPlanByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbcontext.plans.FindAsync(new object[] { id }, cancellationToken);
        }
    }
}
