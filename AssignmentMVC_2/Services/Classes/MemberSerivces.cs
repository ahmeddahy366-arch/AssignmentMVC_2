using Assignment_MVC_2.Entity;
using AssignmentMVC_2.Repositorys.Interface;
using AssignmentMVC_2.Services.Interfaces;
using AssignmentMVC_2.ViewModel;

namespace AssignmentMVC_2.Services.Classes
{
    public class MemberSerivces : IMemberServces
    {
        private readonly IMembersRepositry _membersRepositry;
        public MemberSerivces(IMembersRepositry membersRepositry)
        {
            _membersRepositry = membersRepositry;
        }
        public async Task<IEnumerable<MemberViewModel>> GetMembersAsync(CancellationToken ct = default)
        {

            var members = await _membersRepositry.GetMembersAsync(ct);
            var MemberViewModel =  members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Phone=m.Phone,
                Email = m.Email,
                Gender = m.Gender

            });
               
            return MemberViewModel;
        }

        public async Task<MemberViewModel?> GetMemberByIdAsync(int id, CancellationToken ct = default)
        {
           var member = await _membersRepositry.GetMemberByIdAsync(id, ct);
            if(member is null)
            {
                return null;
            }
            var MemberViewModel = new MemberDetailsViewModel
            {
               Id = member.Id,
                Name = member.Name,
                Phone = member.Phone,
                Email = member.Email,
                Gender = member.Gender,
                Address = $"{member.Address.Building}-{member.Address.Street}-{member.Address.City}",
                DateOfBairth = member.DateOfBirth.ToString("yyyy-MM-dd")
       
            };
            return MemberViewModel;
        }

        public async Task<bool> AddMemberAsync(CreateMemberViewModel CreateMemberViewModel, CancellationToken ct = default)
        {
            if (await _membersRepositry.AnyAsync(m => m.Email == CreateMemberViewModel.Email)) 
                return false;
            if (await _membersRepositry.AnyAsync(m => m.Phone == CreateMemberViewModel.Phone)) return false;
            var member = new Member()
            {
                Name = CreateMemberViewModel.Name,
                Email = CreateMemberViewModel.Email,
                Phone = CreateMemberViewModel.Phone,
                Gender = CreateMemberViewModel.Gender,
                DateOfBirth = CreateMemberViewModel.DateOfBirth,
                Address = new Address
                {
                    Building = CreateMemberViewModel.BuildingNumber,
                    Street = CreateMemberViewModel.Street,
                    City = CreateMemberViewModel.City
                }
            };
         var resualt=   await _membersRepositry.AddMemberAsync(member, ct);


            return resualt>0;
        }

    }
}
