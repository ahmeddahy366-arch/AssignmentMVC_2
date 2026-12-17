using Assignment_MVC_2.Entity;
using AssignmentMVC_2.ViewModel.MemberViewModels;

namespace AssignmentMVC_2.Services.Interfaces
{
    public interface IMemberServces
    {
        Task<IEnumerable<MemberViewModel>> GetMembersAsync(CancellationToken ct=default);
        Task<MemberViewModel?> GetMemberByIdAsync(int id, CancellationToken ct = default);
        Task<bool> AddMemberAsync(CreateMemberViewModel CreateMemberViewModel, CancellationToken ct = default);
        Task<EditeMemberVIewMode?>  GetMemberAsync( int Id   ,CancellationToken ct = default);
        Task<bool> EditMemberAsync(EditeMemberVIewMode editeMemberVIewMode,CancellationToken ct=default);
        Task<bool> DeleteMemberById(int id ,CancellationToken ct =default);
        Task<string> GetMemberPhotoAsync(int MemebrId, CancellationToken ct = default);

    }
}
