using AutoMapper;
using Gym_Project.Entities;
using Gym_Project.Reposotries.Interfaces;
using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModel.Member;

namespace Gym_Project.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMapper mapper;
        private readonly IGenericRepository<Membership> membershipRepo;

        public IGenericRepository<Member> memberRepo { get; }


        // Inject Auto Mapper From Container
        public MemberService(IGenericRepository<Member> memberRepo 
                           , IMapper mapper
                           , IGenericRepository<Membership> membershipRepo)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
            this.membershipRepo = membershipRepo;
        }


        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);

            // Auto Mapping  => source , Distination , Options
            var memberVM = mapper.Map<IEnumerable<MemberViewModel>>(members);

            return memberVM;
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id , ct);
            if (member is null) return null;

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

        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await memberRepo.AnyAsync(M => M.Email == createMember.Email))
                return false;
            if (await memberRepo.AnyAsync(M => M.PhoneNumber == createMember.Phone))
                return false;

           var member = mapper.Map<Member>(createMember);

            var result = await memberRepo.AddAsync(member, ct) > 0;
            return result;
        }

        public async Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M=> M.ID == id , ct:ct);
            if (member is null)
                return null;

            var MemVM = mapper.Map<UpdateMemberViewModel>(member);

            return MemVM;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
           var member = await memberRepo.GetFirstOrDefault(M=> M.ID == id , ct:ct);
            if (member is null) return false;

            if(await memberRepo.AnyAsync(M => M.Email == updateMember.Email && M.ID != id))
                return false;
            if (await memberRepo.AnyAsync(M => M.PhoneNumber == updateMember.Phone && M.ID != id))
                return false;


             mapper.Map(updateMember, member);

            return await memberRepo.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.ID == id, ct:ct);

            if(member is null) return false;

            var flag = await membershipRepo.AnyAsync(M => M.MemberId == id && M.EndDate > DateTime.Now , ct);

            if(flag) return false;
            return await memberRepo.DeleteAsync(member,ct) > 0;
        }
    }
}
