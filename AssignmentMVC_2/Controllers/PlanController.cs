using AssignmentMVC_2.Services.Interfaces;
using AssignmentMVC_2.ViewModel.PlanViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssignmentMVC_2.Controllers
{
    public class PlanController : Controller
    {
      private  readonly IplanService _planService;
        public PlanController(IplanService planService)
        {
            _planService = planService;
           
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
           
            var planViewModels = await _planService.GetPlansAsync(ct);

            return View(planViewModels);

        }

        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var planViewModel = await _planService.PlanAsync(id, ct);
            if (planViewModel == null)
            {
                TempData["ErrorMessage"] = "Plan not found or cannot be edited.";
                return RedirectToAction("Index");
            }
            return View(planViewModel);
        }

        [HttpPost]

        public async Task<IActionResult> Edit(int id, EditPlanViewModel PLan, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(PLan);

            var result = await _planService.UpdatePlanAsync(id, PLan, ct);
            if (result == false)
            {
                ModelState.AddModelError(string.Empty, "Plan cannot be edited.");
                return View(PLan);
            }

            TempData["SuccessMessage"] = "Plan updated successfully.";
            return RedirectToAction("Index");
        }

       public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            await _planService.ToggleStatusAsync(id, ct);
            return RedirectToAction("Index");
        }
    }
}
