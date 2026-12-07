using Gym_Project.Entities;

namespace Gym_Project.Reposotries.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
    }
}
