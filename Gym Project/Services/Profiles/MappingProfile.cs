using AutoMapper;
using Gym_Project.Entities;
using Gym_Project.ViewModel.Member;

namespace Gym_Project.Services.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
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

                // forMember => dist , opt , source
        }
    }
}
