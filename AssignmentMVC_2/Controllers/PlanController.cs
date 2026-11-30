using Assignment_MVC_2.Context;
using Assignment_MVC_2.Entity;
using AssignmentMVC_2.Repositorys.Classes;
using AssignmentMVC_2.Repositorys.Interface;
using AssignmentMVC_2.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.VisualBasic;

namespace AssignmentMVC_2.Controllers
{
    public class PlanController : Controller
    {
        readonly IplanRepository _iplanRepository;
        private readonly IMemberShipResporty _memberShipResporty;

        public PlanController(IplanRepository iplanRepository, IMemberShipResporty memberShipResporty)
        {
            _iplanRepository = iplanRepository;
            this._memberShipResporty = memberShipResporty;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _iplanRepository.GetPlansAsync(ct);

            return View(plans);

        }
        public async Task<IActionResult> Edit(int id ,CancellationToken ct)
        {

            var plan=await _iplanRepository.PlanAsync(id, ct);
            if(plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

           if( await _memberShipResporty.AnyAsync(m=>m.PlanId==id&& m.EndDate>DateTime.Now))
            {
                return RedirectToAction(nameof(Index));
            }
            else
            {
                var planViewMode = new EditPlanViewModel()
                {
                    Price = plan.Price,
                    Description = plan.Description,
                    NamePlan = plan.Name,
                    DurationDays = plan.DurationDays


                };

            return View(planViewMode);
            }


        }
        [HttpPost]
       public async Task<IActionResult> Edit(int id,EditPlanViewModel planViewModel ,CancellationToken ct= default)
        {

            var planFromDb = await _iplanRepository.PlanAsync(id, ct);
            if (planFromDb is null || !planFromDb.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }

            if (await _memberShipResporty.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now))
            {
                return RedirectToAction(nameof(Index));
            }
        

            planFromDb.Price = planViewModel.Price;
            planFromDb.Description = planViewModel.Description;
            planFromDb.DurationDays = planViewModel.DurationDays;
            planFromDb.UpdateAt = DateTime.Now;
            var resualt = await _iplanRepository.UpdateAsync(ct);

            if (resualt>0)
            {
               return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, "Faild to edit plan");
            return View(planViewModel);
            
        }

    }
}
