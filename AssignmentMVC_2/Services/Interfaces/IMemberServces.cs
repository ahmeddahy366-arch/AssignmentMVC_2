using Assignment_MVC_2.Entity;
using AssignmentMVC_2.ViewModel;

namespace AssignmentMVC_2.Services.Interfaces
{
    public interface IMemberServces
    {
        Task<IEnumerable<MemberViewModel>> GetMembersAsync(CancellationToken ct=default);
        Task<MemberViewModel?> GetMemberByIdAsync(int id, CancellationToken ct = default);
       Task<bool> AddMemberAsync(CreateMemberViewModel CreateMemberViewModel, CancellationToken ct = default);
    }
}
