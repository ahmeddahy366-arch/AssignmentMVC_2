using Assignment_MVC_2.Entity;
using AssignmentMVC_2.ViewModel.TrainerViewModel;
using System.Linq.Expressions;

namespace AssignmentMVC_2.Services.Interfaces
{
    public interface ITrainerServces
    {
        public Task<IEnumerable<TrainerViewModel>> GetTrainersAsync(CancellationToken ct = default);
        public Task<TrainerDetailsViewModel?> GetTrainerAsync(int id, CancellationToken ct = default);
        public Task<TrainerDeletedViewModel?> GetTrainerBYIdAsync(int id, CancellationToken ct = default);
        public Task<TrainerToUpdateViewModel?> GetTrainerByIdAsync(int id, CancellationToken ct = default);
        public Task<bool> EditTrainerAsync(TrainerToUpdateViewModel trainerToUpdateViewModel,CancellationToken ct=default);
        public Task<bool> CreateTrainerAsync(TrainerCreateViewModelClass TrainerCreateViewModelClass, CancellationToken ct=default);
        public Task<bool> DeleteTrainerAsync(TrainerDeletedViewModel trainer, CancellationToken ct = default);
        


    }
}
