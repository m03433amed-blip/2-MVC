using Gym_Project.Contexts;
using Gym_Project.Entities;
using Gym_Project.Reposotries.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Project.Reposotries.Classes
{
    public class MembershipRepository : GenericRepository<Membership> , IMembershipRepository
    {
        private readonly GymDbContext dbContext;

        public MembershipRepository(GymDbContext dbContext):base(dbContext) 
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? exp = null, CancellationToken ct = default)
        {
            return exp is null ?
                await dbContext.Memberships.Include(M => M.Member).Include(P => P.Plan).ToListAsync(ct)
                :
                await dbContext.Memberships.Include(M => M.Member).Include(P => P.Plan).Where(exp).ToListAsync(ct);
        }
    }
}
