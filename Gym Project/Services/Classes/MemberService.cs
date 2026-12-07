using Gym_Project.Reposotries.Interfaces;
using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModel.Member;

namespace Gym_Project.Services.Classes
{
    public class MemberService : IMemberService
    {
        public IMemberRepository memberRepo { get; }

        public MemberService(IMemberRepository memberRepo)
        {
            this.memberRepo = memberRepo;
        }


        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);

            var memberVM = members.Select(M => new MemberViewModel()
            {
                id = M.ID,
                Name = M.Name,
                Email = M.Email,
                Phone = M.PhoneNumber,
                Gender = M.Gender.ToString()
            });
            return memberVM;
        }
    }
}
