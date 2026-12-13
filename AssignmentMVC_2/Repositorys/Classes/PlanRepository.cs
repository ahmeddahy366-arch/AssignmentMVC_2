using Assignment_MVC_2.Context;
using Assignment_MVC_2.Entity;
using AssignmentMVC_2.Repositorys.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AssignmentMVC_2.Repositorys.Classes
{
    public class PlanRepository : IplanRepository
    {
        private readonly GymDbContext _gymDb;

        public PlanRepository(GymDbContext gymDb)
        {
            _gymDb = gymDb;

        }
        public async Task<IEnumerable<Plan>> GetPlansAsync(Expression<Func<Plan, bool>>? predicate, CancellationToken ct=default)
        {
            return predicate is null ?
                   await _gymDb.Plans.AsNoTracking().ToListAsync(ct)
                   : await _gymDb.Plans.AsNoTracking().Where(predicate).ToListAsync(ct);

           
        }

        public async Task<Plan?> PlanAsync(int id, CancellationToken ct = default)
        {
           var plan= await _gymDb.Plans.FindAsync(id, ct);
        
           return (plan);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {

            try
            {

               return await _gymDb.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.Message);
                return 0;

            }
        }
    }
}
