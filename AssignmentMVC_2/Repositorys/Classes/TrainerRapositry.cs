using Assignment_MVC_2.Context;
using Assignment_MVC_2.Entity;
using AssignmentMVC_2.Repositorys.Interface;
using AssignmentMVC_2.ViewModel;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AssignmentMVC_2.Repositorys.Classes
{
    public class TrainerRapositry(GymDbContext gymDbContext) : ITrainerRapositry
    {
        public Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken ct = default)
        {
            return gymDbContext.Trainers.FirstOrDefaultAsync(t => t.Id == id, ct);
        }

        public Task<Trainer?> GetTraineryIdAsync(int id, CancellationToken ct = default)
        {
            return gymDbContext.Trainers.FirstOrDefaultAsync(t => t.Id == id, ct);
        }

        public async Task<IEnumerable<Trainer>> GetTrainersAsync(CancellationToken ct = default)
        {
            return await gymDbContext.Trainers.AsNoTracking().ToListAsync(ct);

        }

        public async Task<bool> AddTrainerAsync(Trainer trainer, CancellationToken ct = default)
        {
            gymDbContext.Trainers.Update(trainer);
            return await SaveChangesAsync(ct) > 0;
        }
        private async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            try
            {
                return await gymDbContext.SaveChangesAsync(ct);

            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default)
        {
         return await  gymDbContext.Trainers.AnyAsync(predicate, ct);

        }

        public async Task<Trainer?> GetTrainerAsync(int id, CancellationToken ct = default)
        {
        return await  gymDbContext.Trainers.FirstOrDefaultAsync(t=>t.Id==id, ct);
        }

        public async Task<int> CreateTrainerAsync(Trainer trainer, CancellationToken ct = default)
        {
            await gymDbContext.Trainers.AddAsync(trainer);
            return await SaveChangesAsync() ;
        }

        public async Task<int> DeletTrainerAsync(Trainer trainer, CancellationToken ct = default)
        {
            var resualt = gymDbContext.Trainers.Remove(trainer);
            
            return await SaveChangesAsync();

        }
    }
    
}
