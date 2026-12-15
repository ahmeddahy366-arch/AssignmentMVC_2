using Assignment_MVC_2.Entity;
using AssignmentMVC_2.Repositorys.Classes;
using AssignmentMVC_2.Repositorys.Interface;
using AssignmentMVC_2.Services.Interfaces;
using AssignmentMVC_2.ViewModel.SessionViewsModel;
using AutoMapper;

namespace AssignmentMVC_2.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepositry _sessionRepositry;
        private readonly ITrainerRapositry _trainerRapositry;

        public SessionService(ISessionRepositry sessionRepositry,ITrainerRapositry   trainerRapositry )
        {
            this._sessionRepositry = sessionRepositry;
            this._trainerRapositry = trainerRapositry;
        }

        public async Task<SessionViewModel?> GetSessionWithTrainerById(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepositry.GetSessionWithTrainerById(id, ct);



            var sessionViewModel = new SessionViewModel
            {
                Id = session.Id,
                TrainerName = session.Trainer.Name,
                Description = session.Description,
                Capacity = session.Capacity,
                StartDate = session.StartDate,
                EndDate = session.EndDate,

            };
            return sessionViewModel;
        }

        public async Task<IEnumerable<SessionViewModel?>> GetSessionWithTrainerAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepositry.GetSessionWithTrainerAsync(ct);


            return sessions.Select(s => new SessionViewModel
            {
                Id = s.Id,
                TrainerName = s.Trainer.Name,
                Description = s.Description,
                Capacity = s.Capacity,
                StartDate = s.StartDate,
                EndDate = s.EndDate,






            });


        }  

         

         
        async Task<UpdateSessionViewModel?> ISessionService.UpdateSessionWithTrainerById(int id, CancellationToken ct)
        {
            var session = await _sessionRepositry.GetSessionWithTrainerById(id, ct);



            var sessionViewModel = new UpdateSessionViewModel
            {
                id = session.Id,
                TrainerId = session.Trainer.Id,
                Description = session.Description,

                StartDate = session.StartDate,
                EndDate = session.EndDate,

            };
            return sessionViewModel;
        }

        public async Task<IEnumerable<TrianerSelectViewModel>> GetAllTrainer(CancellationToken ct = default)
        {
            var trainer = await _trainerRapositry.GetAsync();
         return  trainer.Select(t => new TrianerSelectViewModel
            {
             Id=t.Id,
             Name=t.Name
            });
            
        }

        public async Task<bool> UpdateSession(UpdateSessionViewModel updateSessionViewModel, CancellationToken ct = default)
        {
            var session = await _sessionRepositry.GetByIdAsync(updateSessionViewModel.id);
            if (session is null) return false;



            session.Id = updateSessionViewModel.id;
           session.TrainerId = updateSessionViewModel.TrainerId;

            session.Description = updateSessionViewModel.Description;
          session.StartDate = updateSessionViewModel.StartDate;
           session.EndDate = updateSessionViewModel.EndDate;





            return await _sessionRepositry.UpdateAsync(session) >0;
        }

        public async Task<bool> CreateSessionWithTrainerById( CreateSessionViewModel createSessionViewModel,CancellationToken ct = default)
        {
            if (createSessionViewModel is null) return false;
            var session = new Session
            {
                TrainerId= createSessionViewModel.TrainerId,
                Capacity= createSessionViewModel.Capacity,
                Description= createSessionViewModel.Description,
                StartDate= createSessionViewModel.StartDate,
                EndDate= createSessionViewModel.EndDate,
                

            };
            return await _sessionRepositry.CreateAsync(session)>0;
        }

        public async Task<bool> DeletSession(SessionViewModel sessionViewModel, CancellationToken ct = default)
        {
           var session= await _sessionRepositry.GetByIdAsync( sessionViewModel.Id);
            if (session is null)
                return false;
            return await _sessionRepositry.DeletAsync(session)>0;
        }
    }
    }





