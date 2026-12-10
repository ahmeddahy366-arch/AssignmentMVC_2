using Assignment_MVC_2.Context;
using Assignment_MVC_2.Entity;
using AssignmentMVC_2.Repositorys.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AssignmentMVC_2.Repositorys.Classes
{
    public class MemberShipResporty : IMemberShipResporty
    {
        private readonly GymDbContext _gymDb;
        public MemberShipResporty(GymDbContext gymDb)
        {
            _gymDb = gymDb;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip,bool>> expression,CancellationToken ct=default)
        {

            var AnyBlan = await _gymDb.MemberShips.AnyAsync(expression, ct);
            return (AnyBlan);
        }
    }
}
