using AutoMapper;
using Gym_Project.Entities;
using Gym_Project.ViewModel.Member;
using Gym_Project.ViewModel.Memberships;

namespace Gym_Project.Services.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
            MemberShipMapping();
        }
        private void MemberMapping() {
            CreateMap<Member, MemberViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()))
                .ForMember(D => D.Phone, opt => opt.MapFrom(S => S.PhoneNumber));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D => D.PhoneNumber, opt => opt.MapFrom(S => S.Phone))
                .ForMember(D => D.Address, opt => opt.MapFrom(S => new Address
                {
                    BuildingNumber = S.BuildingNumber,
                    Country = S.City,
                    Street = S.Street
                }));
            CreateMap<Member,UpdateMemberViewModel>()
                .ForMember(D => D.Phone , opt=> opt.MapFrom(s=>s.PhoneNumber))
                .ForMember(D=> D.BuildingNumber , opt=>opt.MapFrom(s=>s.Address.BuildingNumber))
                .ForMember(D => D.City, opt => opt.MapFrom(s => s.Address.Country))
                .ForMember(D => D.Street, opt => opt.MapFrom(s => s.Address.Street));


            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(D => D.PhoneNumber, opt => opt.MapFrom(S => S.Phone))
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((S, D) =>
                {
                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.Country = S.City;
                    D.Address.Street = S.Street;
                    D.UodatedAt = DateTime.Now;
                });
                // forMember => dist , opt , source
        }

        private void MemberShipMapping()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(D => D.MemberName, opt => opt.MapFrom(S => S.Member.Name))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Plan.Name));
        }
    }
}
