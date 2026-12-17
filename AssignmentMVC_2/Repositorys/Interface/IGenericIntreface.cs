using Assignment_MVC_2.Entity;
using System.Linq.Expressions;

namespace AssignmentMVC_2.Repositorys.Interface
{
    public interface IGenericIntreface<Entity> where Entity :BaseEntity 
    {

        public Task<IEnumerable<Entity>> GetAsync( CancellationToken ct = default);
        public Task<Entity?> GetByIdAsync(int id, CancellationToken ct = default);
        public Task<Entity?> GetAsync(Expression<Func<Entity, bool>> predicate, CancellationToken ct = default);
        public Task<int> UpdateAsync(Entity entity, CancellationToken ct = default);
        public Task<bool> AnyAsync(Expression<Func<Entity, bool>> predicate, CancellationToken ct = default);
        public Task<int> CreateAsync(Entity entity, CancellationToken ct = default);
        public Task<int> DeletAsync(Entity entity, CancellationToken ct = default);
        public Task<int> CountAsync(Expression<Func<Entity,bool>> ?predected,CancellationToken ct =default);



    }
}
