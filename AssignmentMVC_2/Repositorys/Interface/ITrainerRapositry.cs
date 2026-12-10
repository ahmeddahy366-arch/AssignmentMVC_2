using Assignment_MVC_2.Entity;
using AssignmentMVC_2.ViewModel;
using System.Linq.Expressions;

namespace AssignmentMVC_2.Repositorys.Interface
{
    public interface ITrainerRapositry
    {

        public Task<IEnumerable<Trainer>> GetTrainersAsync(CancellationToken ct = default);
        public Task<Trainer?> GetTrainerByIdAsync(int id, CancellationToken ct = default);
         public Task<Trainer?> GetTrainerAsync(int id, CancellationToken ct = default);
        public Task<bool> AddTrainerAsync(Trainer trainer, CancellationToken ct = default);
        public Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default);
        public Task<int> CreateTrainerAsync(Trainer trainer,CancellationToken ct=default);
        public Task<int> DeletTrainerAsync(Trainer trainer, CancellationToken ct=default);
        



    }
}
