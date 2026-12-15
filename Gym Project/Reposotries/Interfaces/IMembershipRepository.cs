using Gym_Project.Entities;
using System.Linq.Expressions;

namespace Gym_Project.Reposotries.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<Membership>
    {
        Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership , bool>>? exp = null,CancellationToken ct = default);
    }
}
