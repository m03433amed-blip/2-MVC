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
                Id = M.ID,
                Name = M.Name,
                Email = M.Email,
                Phone = M.PhoneNumber,
                Gender = M.Gender.ToString()
            });
            return memberVM;
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id , ct);
            if (members is null) return null;

            var memberVM = new MemberDetailsViewModel()
            {
                Id= member.ID,
                Name= member.Name,
                Email= member.Email,
                Phone= member.PhoneNumber,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.Country}"
            };
            return memberVM;
        }
    }
}
