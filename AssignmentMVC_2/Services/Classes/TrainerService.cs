using Assignment_MVC_2.Context;
using Assignment_MVC_2.Entity;
using AssignmentMVC_2.Repositorys.Interface;
using AssignmentMVC_2.Services.Interfaces;
using AssignmentMVC_2.ViewModel;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AssignmentMVC_2.Services.Classes
{
    public class TrainerService(ITrainerRapositry trainerRepository,IMapper _mapper) : ITrainerServces
    {
        public async Task<bool> EditTrainerAsync(TrainerToUpdateViewModel trainerToUpdateViewModel, CancellationToken ct = default)
        {
            if (trainerToUpdateViewModel is null) return false;
            if (await trainerRepository.AnyAsync(t => t.Phone == trainerToUpdateViewModel.Phone && t.Id!= trainerToUpdateViewModel.id)) return false;
            if (await trainerRepository.AnyAsync(t => t.Email == trainerToUpdateViewModel.Email && t.Id != trainerToUpdateViewModel.id)) return false;
            var trainer = _mapper.Map<Trainer>(trainerToUpdateViewModel);
            if (trainer is null) return false;

            return await trainerRepository.AddTrainerAsync(trainer, ct);
        }

        public async Task<bool> CreateTrainerAsync(TrainerCreateViewModelClass TrainerCreateViewModelClass, CancellationToken ct = default)
        {

            if (await trainerRepository.AnyAsync(t => t.Phone == TrainerCreateViewModelClass.Phone)) return false;
            if (await trainerRepository.AnyAsync(t => t.Email == TrainerCreateViewModelClass.Email)) return false;
            var Trainer = _mapper.Map<Trainer>(TrainerCreateViewModelClass);
            var resualt = await trainerRepository.CreateTrainerAsync(Trainer, ct);
            return resualt > 0;


        }

        public async Task<bool> DeleteTrainerAsync(TrainerDeletedViewModel trainer, CancellationToken ct = default)
        {
            if (trainer==null) return false;
           var ConvertTrainer= _mapper.Map<Trainer>(trainer);
            var resualt=  await trainerRepository.DeletTrainerAsync(ConvertTrainer, ct);
            return resualt > 0;

        }

        public async Task<TrainerDetailsViewModel?> GetTrainerAsync(int id, CancellationToken ct = default)
        {
          var TrainerById = await trainerRepository.GetTrainerByIdAsync(id, ct);
            return _mapper.Map<TrainerDetailsViewModel?>(TrainerById);

        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerByIdAsync(int id, CancellationToken ct = default)
        {
           var trainer = await trainerRepository.GetTrainerAsync(id, ct);
           return  _mapper.Map<TrainerToUpdateViewModel?>(trainer);
        }

        public async Task<IEnumerable<TrainerViewModel>> GetTrainersAsync(CancellationToken ct = default)
        {
                var trainers = await trainerRepository.GetTrainersAsync(ct);
                return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }
      
             public  async Task<TrainerDeletedViewModel?> GetTrainerBYIdAsync(int id, CancellationToken ct = default)
             { 

               var trainer = await trainerRepository.GetTrainerByIdAsync(id, ct);
               return _mapper.Map<TrainerDeletedViewModel>(trainer);



             }

    }
}
