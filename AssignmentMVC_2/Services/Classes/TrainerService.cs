using Assignment_MVC_2.Context;
using Assignment_MVC_2.Entity;
using AssignmentMVC_2.Repositorys.Interface;
using AssignmentMVC_2.Services.Interfaces;
using AssignmentMVC_2.ViewModel.TrainerViewModel;
using AssignmentMVC_2.ViewModel.MemberViewModels;


using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace AssignmentMVC_2.Services.Classes
{
    public class TrainerService(ITrainerRapositry trainerRepository,IMapper _mapper) : ITrainerServces
    {
     public async Task<bool> EditTrainerAsync(TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            if (model is null) return false;
            var Phone = await trainerRepository.AnyAsync(t => t.Phone == model.Phone && t.Id != model.id);
            var Email = await trainerRepository.AnyAsync(t => t.Email == model.Email && t.Id != model.id);
            if (Email) return false;
            if (Phone) return false;


            var trainer = await trainerRepository.GetAsync(t => t.Id == model.id, ct);
            if (trainer is null) return false;
            var Mapping = _mapper.Map(model, trainer);
         
            return await trainerRepository.UpdateAsync(trainer, ct)>0;
        }

        public async Task<bool> CreateTrainerAsync(TrainerCreateViewModelClass TrainerCreateViewModelClass, CancellationToken ct = default)
        {

            if (await trainerRepository.AnyAsync(t => t.Phone == TrainerCreateViewModelClass.Phone)) return false;
            if (await trainerRepository.AnyAsync(t => t.Email == TrainerCreateViewModelClass.Email)) return false;
            var Trainer = _mapper.Map<Trainer>(TrainerCreateViewModelClass);
            var resualt = await trainerRepository.CreateAsync(Trainer, ct);
            return resualt > 0;


        }

        public async Task<bool> DeleteTrainerAsync(TrainerDeletedViewModel trainer, CancellationToken ct = default)
        {
            if (trainer==null) return false;
           var ConvertTrainer= _mapper.Map<Trainer>(trainer);
            var resualt=  await trainerRepository.DeletAsync(ConvertTrainer, ct);
            return resualt > 0;

        }

        public async Task<TrainerDetailsViewModel?> GetTrainerAsync(int id, CancellationToken ct = default)
        {
          var TrainerById = await trainerRepository.GetByIdAsync(id, ct);
            return _mapper.Map<TrainerDetailsViewModel?>(TrainerById);

        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerByIdAsync(int id, CancellationToken ct = default)
        {
           var trainer = await trainerRepository.GetAsync(t=>t.Id==id, ct);
           return  _mapper.Map<TrainerToUpdateViewModel?>(trainer);
        }

        public async Task<IEnumerable<TrainerViewModel>> GetTrainersAsync(CancellationToken ct = default)
        {
                var trainers = await trainerRepository.GetAsync(ct);
                return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }
      
             public  async Task<TrainerDeletedViewModel?> GetTrainerBYIdAsync(int id, CancellationToken ct = default)
             { 

               var trainer = await trainerRepository.GetByIdAsync(id, ct);
               return _mapper.Map<TrainerDeletedViewModel>(trainer);



             }

    }
}
