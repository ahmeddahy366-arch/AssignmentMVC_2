using Assignment_MVC_2.Entity;
using AssignmentMVC_2.ViewModel;
using AutoMapper;

namespace AssignmentMVC_2.Profiles
{
    public class MemberProfile:Profile
    {
        public MemberProfile()
        {
            CreateMemebrProfile();
            CreatPlanProfile();

        }
        private void CreateMemebrProfile()
        {
            CreateMap<Member, MemberViewModel>()
            .ForMember(m => m.Gender, opt => opt.MapFrom(m => m.Gender.ToString()));
            CreateMap<Member, MemberDetailsViewModel>()
            .ForMember(m=>m.Address,opt=>opt.MapFrom(m=> $"{m.Address.Building}-{m.Address.Street}-{m.Address.City}"))
            .ForMember(m => m.DateOfBirth, opt => opt.MapFrom(m => m.DateOfBirth.ToString("yyyy-MM-dd")));
            CreateMap<CreateMemberViewModel, Member>()
            .ForMember(m => m.Address, opy => opy.MapFrom(src => new Address
            {
                Building = src.BuildingNumber,
                Street = src.Street,
                City = src.City
            }));

            CreateMap<EditeMemberVIewMode, Member>()
            .ForMember(m => m.Address, opy => opy.MapFrom(src => new Address
            {
                Building = src.BuildingNumber,
                Street = src.Street,
                City = src.City
            }));

        }
        private void CreatPlanProfile()
        {
            CreateMap<Plan, PlanViewModel>();
        }
    }
}
