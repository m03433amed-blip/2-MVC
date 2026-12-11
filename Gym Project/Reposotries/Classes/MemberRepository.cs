using Gym_Project.Contexts;
using Gym_Project.Entities;
using Gym_Project.Reposotries.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Project.Reposotries.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<int> AddAsync(Member entity, CancellationToken ct = default)
        {
            dbContext.Members.Add(entity);
            return await SaveAsync(ct);   // saveChanges()
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        {
            return  await dbContext.Members.AnyAsync(exp, ct);
        }

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
           dbContext.Members.Remove(member);
            return await SaveAsync(ct);
        }

        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Members.FindAsync(id, ct);
        }

        public async Task<Member?> GetFirstOrDefault(Expression<Func<Member, bool>> exp, CancellationToken ct = default)
        {
           return await dbContext.Members.FirstOrDefaultAsync(exp, ct);
        }

        public Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
