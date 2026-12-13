using Assignment_MVC_2.Entity;
using System.Linq.Expressions;

namespace AssignmentMVC_2.Repositorys.Interface
{
    public interface IMemberShipResporty:IGenericIntreface<MemberShip>
    {
        Task<IEnumerable<MemberShip>> GetMemberShipsAsync(Expression<Func<MemberShip, bool>>? expression = null, CancellationToken ct = default);
         Task<bool> CancelMemebrShip(int id, CancellationToken ct = default);
        Task<DateTime?> LasteEndDate(int MemberId, DateTime now, CancellationToken ct = default);


    }
}
