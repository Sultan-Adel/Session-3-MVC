using System.Linq.Expressions;
using Mvc_3.entites;

namespace Mvc_3.Repositories
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<membership, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
