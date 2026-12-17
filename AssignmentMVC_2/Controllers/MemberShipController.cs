using Assignment_MVC_2.Entity;
using AssignmentMVC_2.Services.Interfaces;
using AssignmentMVC_2.ViewModel.MemberShipsViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AssignmentMVC_2.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService memberShip;

        public MemberShipController(IMemberShipService MemberShip)
        {
            this.memberShip = MemberShip;
        }
        public async Task<IActionResult> Index(CancellationToken ct =default)
        {
            var membership =await memberShip.GetMemberShipsAsync(ct);
            return View(membership);
        }
        public async Task<IActionResult> Create()
        {
         ViewBag.Members= new SelectList( await memberShip.MemebrSelectAllAsync(),"Id","Name");
         ViewBag.Plans = new SelectList( await  memberShip.planSelectAllAsync(), "Id", "Name");

            
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel createMemberShipViewModel,CancellationToken ct =default)
        {
            if(ModelState.IsValid)
            {
               if (await memberShip.CraeteMemberShipAsync(createMemberShipViewModel, ct)) 
                 {
                    TempData["SuccessMessage"] = "Create MemberShip successfully.";


                    return RedirectToAction(nameof(Index));

                }




                ModelState.AddModelError(string.Empty, "Can't Create MemberShip");
            }



            ViewBag.Members = new SelectList(await memberShip.MemebrSelectAllAsync(), "Id", "Name");
            ViewBag.Plans = new SelectList(await memberShip.planSelectAllAsync(), "Id", "Name");


            return View(createMemberShipViewModel);
        }

        public async Task<IActionResult> Cancel(int id,CancellationToken ct =default)
        {
        var member=  await memberShip.CancelMemberShipAsync(id, ct);
            if (!member)
            {
                TempData["ErorrMessege"] = $"Cannot Cancel {id} Becase No found ID";
                return RedirectToAction(nameof(Index));


            }
            else
            {


                TempData["SuccessMessage"] = " Cancel successfully.";


                return RedirectToAction(nameof(Index));
            }
        }
    }
}
