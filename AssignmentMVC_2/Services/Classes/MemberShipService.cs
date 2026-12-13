using Assignment_MVC_2.Entity;
using AssignmentMVC_2.Repositorys.Interface;
using AssignmentMVC_2.Services.Interfaces;
using AssignmentMVC_2.ViewModel.MemberShipsViewModel;
using AutoMapper;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using Microsoft.IdentityModel.Tokens;

namespace AssignmentMVC_2.Services.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMemberShipResporty shipResporty;
        private readonly IMapper mapper;
        private readonly IplanRepository _iplanRepository;
        private readonly IMembersRepositry _membersRepositry;

        public MemberShipService(IMemberShipResporty shipResporty,IMapper mapper,IplanRepository iplanRepository,IMembersRepositry membersRepositry)
        {
            this.shipResporty = shipResporty;
            this.mapper = mapper;
            this._iplanRepository = iplanRepository;
            this._membersRepositry = membersRepositry;
        }

        public async Task<bool> CancelMemberShipAsync(int id, CancellationToken ct = default)
        {
           var memberShip=await shipResporty.GetAsync(m => m.Id == id && m.EndDate > DateTime.Now);
            if (memberShip is null) return false;
            if (memberShip.StartDate>DateTime.Now)
            {
                return await shipResporty.CancelMemebrShip(memberShip.Id);
            }
            else
            {
                memberShip.EndDate = DateTime.Now;
                memberShip.UpdateAt = DateTime.Now;
             return await  shipResporty.UpdateAsync(memberShip,ct)>0;
            }
            
        }

        public async Task<bool> CraeteMemberShipAsync(CreateMemberShipViewModel CreateMemberShipViewModel, CancellationToken ct = default)
        {
           if( !await _membersRepositry.AnyAsync(m => m.Id == CreateMemberShipViewModel.MemberId) )return false;
            var plan =await _iplanRepository.PlanAsync(CreateMemberShipViewModel.PlanId);
            if (plan is null || !plan.IsActive) return false;

            var StarDate = CreateMemberShipViewModel.StartDate ?? DateTime.Now;
            if (StarDate.Date < DateTime.Today) return false;

            var lastEndDate = await shipResporty.LasteEndDate(CreateMemberShipViewModel.MemberId, DateTime.Now, ct);

            if (lastEndDate.HasValue && StarDate < lastEndDate.Value)
                StarDate = lastEndDate.Value;
            var MemberShip = new MemberShip
            {
                MemberId = CreateMemberShipViewModel.MemberId,
                PlanId = CreateMemberShipViewModel.PlanId,
                StartDate = StarDate,
                EndDate = StarDate.AddDays(plan.DurationDays)


            };


          return await shipResporty.CreateAsync(MemberShip)>0;
           
        }

        public async Task<IEnumerable<MemberShipViewModel>> GetMemberShipsAsync(CancellationToken ct = default)
        {
         var memberShips=   await shipResporty.GetMemberShipsAsync(ct:ct);
          return  mapper.Map<IEnumerable<MemberShipViewModel>>(memberShips);
        }

       
        public async Task<IEnumerable<MemberSelectAllAsync>> MemebrSelectAllAsync(CancellationToken ct = default)
        {
            var result = await _membersRepositry.GetAsync(ct);
           return mapper.Map<IEnumerable<MemberSelectAllAsync>>(result);
        }

        public async Task<IEnumerable<PlanSelectAllAsync>> planSelectAllAsync(CancellationToken ct = default)
        {
            var result = await _iplanRepository.GetPlansAsync(p=>p.IsActive==true,ct);
            return mapper.Map<IEnumerable<PlanSelectAllAsync>>(result);

        }
    }
}
