using Assignment_MVC_2.Entity;
using AssignmentMVC_2.ViewModel.SessionViewsModel;

namespace AssignmentMVC_2.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetSessionWithTrainerAsync(CancellationToken ct =default);
        Task<SessionViewModel?> GetSessionWithTrainerById(int id, CancellationToken ct = default);

        Task<UpdateSessionViewModel?> UpdateSessionWithTrainerById(int id, CancellationToken ct = default);
        Task<IEnumerable<TrianerSelectViewModel>> GetAllTrainer(CancellationToken ct =default  );
        Task<bool> UpdateSession(UpdateSessionViewModel updateSessionViewModel, CancellationToken ct = default);
        Task<bool> CreateSessionWithTrainerById(CreateSessionViewModel createSessionViewModel, CancellationToken ct = default);

        Task<bool> DeletSession( SessionViewModel sessionViewModel ,CancellationToken ct = default);


    }
}
