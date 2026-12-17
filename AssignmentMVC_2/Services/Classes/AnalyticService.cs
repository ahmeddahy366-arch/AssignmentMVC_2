using AssignmentMVC_2.Repositorys.Interface;
using AssignmentMVC_2.Services.Interfaces;
using AssignmentMVC_2.ViewModel;

namespace AssignmentMVC_2.Services.Classes
{
    public class AnalyticService : IAnalyticService
    {
        private readonly IMemberShipResporty _memberShipRepository;
        private readonly IMembersRepositry _membersRepository;
        private readonly IplanRepository _iplanRepository;
        private readonly ISessionRepositry _sessionRepositry;
        private readonly ITrainerRapositry _trainerRapositry;

        public AnalyticService(IMemberShipResporty memberShipRepository,
                              IMembersRepositry membersRepository,
                              IplanRepository iplanRepository ,
                              ISessionRepositry sessionRepositry,
                              ITrainerRapositry  trainerRapositry)
        {
            this._memberShipRepository = memberShipRepository;
            this._membersRepository = membersRepository;
            this._iplanRepository = iplanRepository;
            this._sessionRepositry = sessionRepositry;
            this._trainerRapositry = trainerRapositry;
        }


       async Task<AnalyticViewModel> IAnalyticService.GetAllCountAsync(CancellationToken ct)
        {
           var AllPlan= await _iplanRepository.GetPlansAsync(p=>p.IsActive==true);
            return new AnalyticViewModel
            {
                TotalMember  = await _membersRepository.CountAsync(null, ct),
                TotalTrainer = await _trainerRapositry.CountAsync(null, ct),
                ActivePlan = AllPlan.Count(),
                MemberActive = await _membersRepository.CountAsync(m => m.MemberShip.Any(s => s.EndDate > DateTime.Now && s.StartDate > DateTime.Now), ct),
                SessionCompleted = await _sessionRepositry.CountAsync(s => s.EndDate < DateTime.Now,ct),
                SessionOngoing = await _sessionRepositry.CountAsync(s=>s.EndDate>DateTime.Now&&s.StartDate<=DateTime.Now ,ct),

                 SessionUpcoiming  = await _sessionRepositry.CountAsync(s => s.StartDate > DateTime.Now, ct)







            };
        }
    }
}
