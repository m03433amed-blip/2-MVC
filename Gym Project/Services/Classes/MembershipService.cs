using AutoMapper;
using Gym_Project.Reposotries.Interfaces;
using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModel.Memberships;

namespace Gym_Project.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository membershipRepo;
        private readonly IMapper mapper;

        public MembershipService(IMembershipRepository membershipRepo , IMapper mapper)
        {
            this.membershipRepo = membershipRepo;
            this.mapper = mapper;
        }
        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default)
        {
            var memberships = await membershipRepo.GetAllMembershipsWithMemberAndPlanAsync(ct : ct);
            var memberShipViewModel = mapper.Map<IEnumerable< MembershipViewModel >> (memberships);

            return memberShipViewModel;
        }
    }
}
