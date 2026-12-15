using Gym_Project.Contexts;
using Gym_Project.Entities;
using Gym_Project.Reposotries.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Project.Reposotries.Classes
{
    public class MemberRepository : GenericRepository<Member> ,IMemberRepository
    {
        private readonly GymDbContext dbContext;

        public MemberRepository(GymDbContext dbContext) : base(dbContext) 
        {
            this.dbContext = dbContext;
        }
    }
}
