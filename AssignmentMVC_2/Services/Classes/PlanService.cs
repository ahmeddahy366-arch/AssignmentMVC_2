using AssignmentMVC_2.Repositorys.Interface;
using AssignmentMVC_2.Services.Interfaces;
using AssignmentMVC_2.ViewModel.PlanViewModel;
using AutoMapper;

namespace AssignmentMVC_2.Services.Classes
{
    public class PlanService : IplanService
    {
        private readonly IplanRepository _iplanRepository;
        private readonly IMemberShipResporty _memberShipResporty;
        private readonly IMapper _mapper;

        public PlanService(IplanRepository iplanRepository, IMemberShipResporty memberShipResporty,IMapper mapper)
        {
            _iplanRepository = iplanRepository;
            _memberShipResporty = memberShipResporty;
            this._mapper = mapper;
        }

        public async Task<List<PlanViewModel>> GetPlansAsync(CancellationToken ct)
        {
            var plans = await _iplanRepository.GetPlansAsync(predicate: null, ct: ct);
           return _mapper.Map<List<PlanViewModel>>(plans);
        }

        public async Task<EditPlanViewModel> PlanAsync(int id, CancellationToken ct)
        {
            var plan = await _iplanRepository.PlanAsync(id, ct);
            if (plan is null || !plan.IsActive) return null;

            if (await _memberShipResporty.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now)) return null;

            return new EditPlanViewModel()
            {
                Price = plan.Price,
                Description = plan.Description,
                NamePlan = plan.Name,
                DurationDays = plan.DurationDays
            };
        }

        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct)
        {
            var planFromDb = await _iplanRepository.PlanAsync(id, ct);
            if (planFromDb is null || !planFromDb.IsActive) return false;

            if (await _memberShipResporty.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now)) return false;

            planFromDb.Price = plan.Price;
            planFromDb.Description = plan.Description;
            planFromDb.DurationDays = plan.DurationDays;
            planFromDb.UpdateAt = DateTime.Now;

            return await _iplanRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> ToggleStatusAsync(int id, CancellationToken ct)
        {
            var plan = await _iplanRepository.PlanAsync(id, ct);
            if (plan is null) return false;

            plan.IsActive = !plan.IsActive;
            return await _iplanRepository.UpdateAsync(ct) > 0;
        }
    }
}
