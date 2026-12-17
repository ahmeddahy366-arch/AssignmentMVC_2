using Assignment_MVC_2.Context;
using Assignment_MVC_2.Entity;
using AssignmentMVC_2.Repositorys.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AssignmentMVC_2.Repositorys.Classes
{       
    public class GenericInterface<Entity> : IGenericIntreface<Entity> where Entity: BaseEntity
    {
        private readonly GymDbContext _gymDbContext;

        public GenericInterface(GymDbContext gymDbContext)
        {
            _gymDbContext = gymDbContext;
        }
        public async Task<bool> AnyAsync(System.Linq.Expressions.Expression<Func<Entity, bool>> predicate, CancellationToken ct = default)
        {
            return await _gymDbContext.Set<Entity>().AnyAsync(predicate, ct);

        }

        public async Task<int> CreateAsync(Entity entity, CancellationToken ct = default)
        {
            await _gymDbContext.Set<Entity>().AddAsync(entity);
            return await SaveChangesAsync();
        }        

        public async Task<int> DeletAsync(Entity trainer, CancellationToken ct = default)
        {
            var resualt = _gymDbContext.Set<Entity>().Remove(trainer);

            return await SaveChangesAsync();

        }
      

        public Task<Entity?> GetAsync(System.Linq.Expressions.Expression<Func<Entity, bool>> predicate, CancellationToken ct = default)
        {
            return _gymDbContext.Set<Entity>().FirstOrDefaultAsync(predicate, ct);
        }

        public Task<Entity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return _gymDbContext.Set<Entity>().FirstOrDefaultAsync(t => t.Id == id, ct);
        }

        public async Task<IEnumerable<Entity>> GetAsync(CancellationToken ct = default)
        {
            return await _gymDbContext.Set<Entity>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<int> UpdateAsync(Entity trainer, CancellationToken ct = default)
        {
            _gymDbContext.Set<Entity>().Update(trainer);

            return await SaveChangesAsync(ct);
        }
        private async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            try
            {
                return await _gymDbContext.SaveChangesAsync(ct);

            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<int> CountAsync(Expression<Func<Entity, bool>> ?predected, CancellationToken ct = default)
        {
            return predected is null ? await _gymDbContext.Set<Entity>().CountAsync(ct) : await _gymDbContext.Set<Entity>().CountAsync(predected,ct);
        }
    }
}
