using Assignment_MVC_2.Enm;
using Assignment_MVC_2.Entity;
using AssignmentMVC_2.ViewModel.MemberShipsViewModel;
using AssignmentMVC_2.ViewModel.MemberViewModels;
using AssignmentMVC_2.ViewModel.PlanViewModel;
using AssignmentMVC_2.ViewModel.TrainerViewModel;
using AutoMapper;

namespace AssignmentMVC_2.Profiles
{
    public class MemberProfile:Profile
    {
        public MemberProfile()
        {
            CreateMemebrProfile();
            CreatPlanProfile();
            CreateTrainerProfile();
            CreateMemberShipProfile();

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
        private void CreateTrainerProfile()
        {
            CreateMap<Trainer, TrainerViewModel>()
            .ForMember(t => t.Speciality, opt => opt.MapFrom(t => t.speciality.ToString()))
            .ForMember(t => t.Address, opt => opt.MapFrom(t => $"{t.Address.Building}-{t.Address.Street}-{t.Address.City}"));
            CreateMap<Trainer, TrainerDetailsViewModel>()
               .ForMember(t => t.Speciality, opt => opt.MapFrom(t => t.speciality.ToString()))
            .ForMember(t => t.Address, opt => opt.MapFrom(t => $"{t.Address.Building}-{t.Address.Street}-{t.Address.City}"));
            CreateMap<Trainer, TrainerToUpdateViewModel>()
           .ForMember(t => t.BuildingNumber, src => src.MapFrom(t => t.Address.Building))
           .ForMember(t => t.Street, src => src.MapFrom(t => t.Address.Street))
           .ForMember(t => t.City, src => src.MapFrom(t => t.Address.City));
            CreateMap<TrainerToUpdateViewModel, Trainer>()
           .ForMember(t => t.speciality, opt => opt.MapFrom(t => t.Speciality.ToString()))
            .ForMember(t => t.Address, opt => opt.MapFrom(src => new Address
             {
                 Building = src.BuildingNumber,
                 Street = src.Street,
                 City = src.City
             }));
            CreateMap<TrainerCreateViewModelClass, Trainer>()
           .ForMember(t => t.speciality, opt => opt.MapFrom(t => t.Speciality.ToString()))
            .ForMember(t => t.Address, opt => opt.MapFrom(src => new Address
             {
                 Building = src.BuildingNumber,
                 Street = src.Street,
                 City = src.City
             }));
        
            CreateMap<Trainer, TrainerDeletedViewModel>().ReverseMap()
            .ForMember(t => t.speciality, t => t.MapFrom(t => t.Speciality.ToString()));





        }
        private void CreateMemberShipProfile()
        {
            CreateMap<MemberShip, MemberShipViewModel>()
            .ForMember(m => m.PlanName, opt => opt.MapFrom(s => s.Plan.Name))
            .ForMember(m => m.MemberName, opt => opt.MapFrom(s => s.Member.Name));
            CreateMap<Plan, PlanSelectAllAsync>();
            CreateMap<Member, MemberSelectAllAsync>();



        }
    }
}
