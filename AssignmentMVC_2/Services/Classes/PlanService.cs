using AssignmentMVC_2.Repositorys.Interface;
using AssignmentMVC_2.Services.Interfaces;
using AssignmentMVC_2.ViewModel;

namespace AssignmentMVC_2.Services.Classes
{
    public class PlanService : IplanService
    {
        private readonly IplanRepository _iplanRepository;
        private readonly IMemberShipResporty _memberShipResporty;

        public PlanService(IplanRepository iplanRepository, IMemberShipResporty memberShipResporty)
        {
            _iplanRepository = iplanRepository;
            _memberShipResporty = memberShipResporty;
        }

        public async Task<List<PlanViewModel>> GetPlansAsync(CancellationToken ct)
        {
            var plans = await _iplanRepository.GetPlansAsync(ct);
            return plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                NamePlan = p.Name,
                Price = p.Price,
                DurationDays = p.DurationDays,
                Description = p.Description,
                IsActive = p.IsActive
            }).ToList();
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
