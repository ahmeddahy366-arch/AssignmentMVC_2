using Assignment_MVC_2.Entity;
using AssignmentMVC_2.Services.Interfaces;
using AssignmentMVC_2.ViewModel.TrainerViewModel;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;

namespace AssignmentMVC_2.Controllers
{
    public class TrainerController(ITrainerServces trainerService) : Controller
    {
        public async Task<IActionResult> Index()
        {
           var trainers = await trainerService.GetTrainersAsync();
           return View(trainers);
        }

        public async Task<IActionResult> Details(int id)
        {
           var trainer = await trainerService.GetTrainerAsync(id);
            if(trainer is  null)
            {
                TempData["ErrorMessage"] = $"Trainer with ID {id} not found.";
                return RedirectToAction("Index");
            }

             return View(trainer);
        }
        public async Task<IActionResult> Edit( int id,CancellationToken ct=default)
        {
            var trainer = await trainerService.GetTrainerByIdAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = $"Trainer with ID {id} not found.";
                return RedirectToAction("Index");
            }

            return View(trainer);
        }
        [HttpPost]
        [DisplayName("Edit Trainer")]
        public async Task<IActionResult> Edit(TrainerToUpdateViewModel trainerToUpdateViewModel, CancellationToken ct = default)
        {
            if(ModelState.IsValid is false)
            {
                ModelState.AddModelError(string.Empty, "Please correct the errors in the form.");
            }
            var result = await trainerService.EditTrainerAsync(trainerToUpdateViewModel, ct);

            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to update trainer. Please try again.";
                return View(trainerToUpdateViewModel);
            }
            else
            {

                TempData["successMessage"] = "Trainer updated successfully.";

                return RedirectToAction("Index");
            }

          
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [DisplayName("Create Trainer")]
        public async Task<IActionResult> Create(TrainerCreateViewModelClass trainer,CancellationToken ct=default)
        {
            if (ModelState.IsValid is false)
            {
                ModelState.AddModelError(string.Empty, "Please correct the errors in the form.");
            }
            var result = await trainerService.CreateTrainerAsync(trainer, ct);

            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to update trainer. Please try again.";
                return View(trainer);
            }

            TempData["successMessage"] = "Trainer updated successfully.";

            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Delete( int id ,CancellationToken ct=default )
        {

         var trainer=  await trainerService.GetTrainerBYIdAsync(id, ct);
            if (trainer == null)
            {

                TempData["ErrorMessege"] = " NO found Trainer ";
                return RedirectToAction("Index");


            }
            return View(trainer);
           
            

        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> Deleted(TrainerDeletedViewModel trainer, CancellationToken ct = default)
        {
            if (trainer == null)
            {
                TempData["ErrorMessege"] = "I cannot deleted trainer Because NO found Trainer ";
                return RedirectToAction("Index");
            }

            await trainerService.DeleteTrainerAsync(trainer, ct);
            TempData["successMessage"] = "Trainer Deleted successfully.";
            return RedirectToAction("Index");

        }



    }

}
