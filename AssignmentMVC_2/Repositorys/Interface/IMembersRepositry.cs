using Assignment_MVC_2.Entity;
using AssignmentMVC_2.ViewModel;
using System.Linq.Expressions;

namespace AssignmentMVC_2.Repositorys.Interface
{
    public interface IMembersRepositry
    {
      Task<IEnumerable<Member>> GetMembersAsync(CancellationToken ct=default);
        Task<Member?> GetMemberByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddMemberAsync(Member member, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default);
        Task<Member?> GetMemberById(int id, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(Member member, CancellationToken ct = default);
        Task<bool> Delete(int id,CancellationToken ct =default);
       
    }
}
