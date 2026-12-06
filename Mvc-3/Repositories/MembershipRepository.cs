using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Mvc_3.context;
using Mvc_3.entites;

namespace Mvc_3.Repositories
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly gymdbcontext _dbcontext;

        public MembershipRepository(gymdbcontext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<bool> AnyAsync(Expression<Func<membership, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbcontext.memberships.AnyAsync(predicate, cancellationToken);
        }
    }
}
