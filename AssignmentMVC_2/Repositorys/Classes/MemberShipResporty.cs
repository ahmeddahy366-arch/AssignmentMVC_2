using Assignment_MVC_2.Context;
using Assignment_MVC_2.Entity;
using AssignmentMVC_2.Repositorys.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AssignmentMVC_2.Repositorys.Classes
{
    public class MemberShipResporty : GenericInterface<MemberShip>, IMemberShipResporty
    {
        private readonly GymDbContext _gymDb;
        public MemberShipResporty(GymDbContext gymDb) : base(gymDb)
        {
            _gymDb = gymDb;
        }

        public async Task<bool> CancelMemebrShip(int id, CancellationToken ct = default)
        {
            var memberShip = await _gymDb.MemberShips.FirstOrDefaultAsync(m => m.Id == id);
            if (memberShip is null)
                return false;
            _gymDb.MemberShips.Remove(memberShip);
            return await _gymDb.SaveChangesAsync(ct) > 0;
        }

        public async Task<IEnumerable<MemberShip>> GetMemberShipsAsync(Expression<Func<MemberShip, bool>>? expression = null, CancellationToken ct = default)
        {
            return expression == null ?
            await _gymDb.MemberShips.Include(p => p.Plan).Include(m => m.Member).AsNoTracking().ToListAsync()
            : await _gymDb.MemberShips.Include(p => p.Plan).Include(m => m.Member).Where(expression).AsNoTracking().ToListAsync();

        }

        public async Task<DateTime?> LasteEndDate(int MemberId, DateTime now, CancellationToken ct = default)
        {
           return await _gymDb.MemberShips.Where(M => M.MemberId == MemberId && M.EndDate > now).MaxAsync(m => (DateTime?)m.EndDate);
        }

        private async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            try
            {
                return await _gymDb.SaveChangesAsync(ct);

            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}