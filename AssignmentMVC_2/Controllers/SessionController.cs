using Assignment_MVC_2.Entity;
using AssignmentMVC_2.Services.Classes;
using AssignmentMVC_2.Services.Interfaces;
using AssignmentMVC_2.ViewModel.SessionViewsModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AssignmentMVC_2.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            this._sessionService = sessionService;
        }
        public async Task<IActionResult> Index( CancellationToken ct =default)
        {
           var sessionViewModels= await _sessionService.GetSessionWithTrainerAsync( ct);
      
           
            return View(sessionViewModels);
        }
       public async  Task<IActionResult>  Details( int id ,CancellationToken ct =default)
        {
            var sessionViewModels = await _sessionService.GetSessionWithTrainerById(id,ct);


            return View(sessionViewModels);
        }
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var sessionViewModels = await _sessionService.UpdateSessionWithTrainerById(id, ct);

            ViewBag.Trainers = new SelectList(await _sessionService.GetAllTrainer(), "Id", "Name");
            return View(sessionViewModels);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(UpdateSessionViewModel updateSessionViewModel, CancellationToken ct = default)
        {
            if(ModelState.IsValid)
           {
                var sessionViewModels = await _sessionService.UpdateSession(updateSessionViewModel, ct);

                ViewBag.Trainers = new SelectList(await _sessionService.GetAllTrainer(), "Id", "Name");
                TempData["SuccessMessage"] = "Updated Session successfully.";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError(string.Empty, "Can't Update Session");
            return View(updateSessionViewModel);



        }


       
        public async Task<IActionResult> Create( CancellationToken ct = default)
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetAllTrainer(), "Id", "Name");



            return View();

        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel createSessionViewModel,CancellationToken ct = default)
        {

            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(string.Empty, "Can't Update Session");
                ViewBag.Trainers = new SelectList(await _sessionService.GetAllTrainer(), "Id", "Name");

                return View(createSessionViewModel);
            }
             await _sessionService.CreateSessionWithTrainerById(createSessionViewModel, ct);

            TempData["SuccessMessage"] = "Updated Session successfully.";
            return RedirectToAction("Index");




        }


        public async Task<IActionResult> Delete(int id , CancellationToken ct = default)
        {
           var sessionViewModel=await _sessionService.GetSessionWithTrainerById(id);

           
            return View(sessionViewModel);


        }

        [HttpPost]
        public async Task<IActionResult> Delete( SessionViewModel sessionViewModel, CancellationToken ct = default)
        {
            if (sessionViewModel == null)
            {
                TempData["ErrorMessege"] = "I cannot deleted Session Because NO found Trainer ";
                return RedirectToAction("Index");
            }
            await _sessionService.DeletSession(sessionViewModel, ct);

            TempData["successMessage"] = "Session Deleted successfully.";
            return RedirectToAction("Index");
           

          


        }




    }
}
