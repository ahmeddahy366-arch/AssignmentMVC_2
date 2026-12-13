using Assignment_MVC_2.Entity;
using AssignmentMVC_2.Repositorys.Interface;
using AssignmentMVC_2.Services.Interfaces;
using AssignmentMVC_2.ViewModel.MemberViewModels;
using AutoMapper;

namespace AssignmentMVC_2.Services.Classes
{
    public class MemberSerivces : IMemberServces
    {
        private readonly IMembersRepositry _membersRepositry;
        private readonly IMapper _mapper;

        public MemberSerivces(IMembersRepositry membersRepositry,IMapper mapper)
        {
            _membersRepositry = membersRepositry;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetMembersAsync(CancellationToken ct = default)
        {

            var members = await _membersRepositry.GetAsync(ct);
            var MemberViewModel = _mapper.Map<IEnumerable<MemberViewModel>>(members);
           
               
            return MemberViewModel;
        }

        public async Task<MemberViewModel?> GetMemberByIdAsync(int id, CancellationToken ct = default)
        {
           var member = await _membersRepositry.GetByIdAsync(id, ct);
            if(member is null)
            {
                return null;
            }
            var MemberViewModel = _mapper.Map<MemberDetailsViewModel>(member);
            
            return MemberViewModel;
        }

        public async Task<bool> AddMemberAsync(CreateMemberViewModel CreateMemberViewModel, CancellationToken ct = default)
        {
           
            if (await _membersRepositry.AnyAsync(m => m.Email == CreateMemberViewModel.Email)) 
                return false;
            if (await _membersRepositry.AnyAsync(m => m.Phone == CreateMemberViewModel.Phone)) return false;
            var member = _mapper.Map<Member>(CreateMemberViewModel);
         var resualt=   await _membersRepositry.CreateAsync(member, ct);


            return resualt>0;
        }

       

        async Task<EditeMemberVIewMode?> IMemberServces.GetMemberAsync( int Id,CancellationToken ct)
        {
            
         var member = await _membersRepositry.GetByIdAsync(Id, ct);
            if(member is null)
            {
                return null;
            }
            var MemberViewModel = new EditeMemberVIewMode
            {
                Id = member.Id,
                Name = member.Name,
                Phone = member.Phone,
                Email = member.Email,
                Gender = member.Gender,
                BuildingNumber = member.Address.Building,
                Street = member.Address.Street,
                City=member.Address.City,
                DateOfBirth = member.DateOfBirth
            };
            return MemberViewModel;
        }

        public async Task<bool> EditMemberAsync(EditeMemberVIewMode editeMemberVIewMode, CancellationToken ct = default)
        {
            if ( editeMemberVIewMode is null) return false;

         var MemberAny = await _membersRepositry.AnyAsync(m => m.Email == editeMemberVIewMode.Email && m.Id != editeMemberVIewMode.Id);
            var MemberAny2 =await _membersRepositry.AnyAsync(m => m.Phone == editeMemberVIewMode.Phone && m.Id != editeMemberVIewMode.Id);

            if (  MemberAny2 ||  MemberAny) return false;
          
          var EditMember= _mapper.Map<Member>(editeMemberVIewMode);
            var resualt = await _membersRepositry.UpdateAsync(EditMember, ct);

            return resualt>0;
        }

        public async Task<bool> DeleteMemberById(int id, CancellationToken ct = default)
        {
            var Member = await _membersRepositry.GetAsync(t => t.Id == id,ct);
            if (Member == null) return false;

           var resualt=await _membersRepositry.DeletAsync(Member);
          
            return resualt>0;
            

        }
    }
}
