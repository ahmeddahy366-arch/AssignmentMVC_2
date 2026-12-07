using AssignmentMVC_2.Services.Interfaces;
using AssignmentMVC_2.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace AssignmentMVC_2.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberServces _memberService;
        public MemberController(IMemberServces memberService)
        {
            _memberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var MemberViewModel = await _memberService.GetMembersAsync(ct);
            return View(MemberViewModel);
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            
           var MemberDetailsViewModel = await _memberService.GetMemberByIdAsync(id, ct);
            if (MemberDetailsViewModel is null)
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found.";
                return RedirectToAction("Index");
            }

            return View(MemberDetailsViewModel);
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel createMemberViewModel)
        {
            if(!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please correct the errors in the form.";
                return View(createMemberViewModel);
            }
         var NewMember = await _memberService.AddMemberAsync(createMemberViewModel);
            if (!NewMember)
            {
                TempData["ErrorMessage"] = "Failed to add member.";
                return View(createMemberViewModel);
            }
            else
            {
            TempData["SuccessMessage"] = "Member added successfully.";
                return RedirectToAction("Index");
            }

          
        }
    }
}
