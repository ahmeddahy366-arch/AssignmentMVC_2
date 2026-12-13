using AssignmentMVC_2.ViewModel.PlanViewModel;

namespace AssignmentMVC_2.Services.Interfaces
{
    public interface IplanService
    {
        Task<List<PlanViewModel>> GetPlansAsync(CancellationToken ct);
        Task<EditPlanViewModel> PlanAsync(int id, CancellationToken ct);
        Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct);
        Task<bool> ToggleStatusAsync(int id, CancellationToken ct = default);
    }
}
