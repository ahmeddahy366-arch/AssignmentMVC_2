using AssignmentMVC_2.ViewModel.MemberShipsViewModel;

namespace AssignmentMVC_2.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetMemberShipsAsync(CancellationToken ct = default);
        Task<bool> CancelMemberShipAsync(int id,CancellationToken ct=default);
        Task<IEnumerable<PlanSelectAllAsync>> planSelectAllAsync(CancellationToken ct =default);
        Task<IEnumerable<MemberSelectAllAsync>> MemebrSelectAllAsync(CancellationToken ct = default);
        Task<bool> CraeteMemberShipAsync (CreateMemberShipViewModel CreateMemberShipViewModel ,CancellationToken ct =default);

    }
}
