using AssignmentMVC_2.Services.Interfaces;
using AssignmentMVC_2.ViewModel.MemberViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssignmentMVC_2.Controllers
{
    [Authorize(Roles ="SuperAdmin")]

    public class MemberController : Controller
    {
        private readonly IMemberServces _memberService;
        private readonly IAttachmentService _attachmentService;

        public MemberController(IMemberServces memberService,IAttachmentService attachmentService)
        {
            _memberService = memberService;
            this._attachmentService = attachmentService;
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
            if (!ModelState.IsValid)
            {
                return View(createMemberViewModel);
            }

            var isAdded = await _memberService.AddMemberAsync(createMemberViewModel);
            if (!isAdded)
            {
                ModelState.AddModelError(string.Empty, "Failed to add member. Please try again.");
                return View(createMemberViewModel);
            }

            TempData["SuccessMessage"] = "Member added successfully.";
            return RedirectToAction(nameof(Index));

        }
        public async Task<IActionResult> Edit(int id,CancellationToken ct=default)
        {
            var member = await _memberService.GetMemberAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found.";
                return RedirectToAction("Index");
            }
            return View(member);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(EditeMemberVIewMode editeMemberVIewMode, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
               ModelState.AddModelError(string.Empty, "Please correct the errors in the form.");

                return View(editeMemberVIewMode);
            }
            
              
                var resualt = await _memberService.EditMemberAsync(editeMemberVIewMode, ct);
            if (!resualt)
            {

                TempData["ErrorMessage"] = "Failed to edit member. Please try again.";
                return RedirectToAction("Index");

            }

                 

                TempData["SuccessMessage"] = "Member Edit successfully.";

                return RedirectToAction("Index");
            

        }

        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberByIdAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found.";
                return RedirectToAction("Index");
            }
            return View(member);
        }
        [HttpPost]
        public async Task<IActionResult> Deleted(int id, CancellationToken ct = default)
        {
            var result = await _memberService.DeleteMemberById(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = $"Failed to delete member with ID {id}.";
                return RedirectToAction("Index");
            }

            TempData["SuccessMessage"] = "Member deleted successfully.";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Photos(int id ,CancellationToken ct =default)
        {
         var photo= await _memberService.GetMemberPhotoAsync(id, ct);
            if (string.IsNullOrEmpty(photo)) return NotFound();
        var file = _attachmentService.Getfile(photo, "MemberPhotos");

            return File(file.Value.fileStream, file.Value.contentType);

        }
    }
}
