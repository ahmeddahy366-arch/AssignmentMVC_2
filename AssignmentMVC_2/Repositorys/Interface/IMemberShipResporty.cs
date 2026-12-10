using Assignment_MVC_2.Entity;
using System.Linq.Expressions;

namespace AssignmentMVC_2.Repositorys.Interface
{
    public interface IMemberShipResporty
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip,bool>> expression, CancellationToken ct = default);
    }
}
