using Gym_Project.ViewModel.Memberships;

namespace Gym_Project.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default);
    }
}
