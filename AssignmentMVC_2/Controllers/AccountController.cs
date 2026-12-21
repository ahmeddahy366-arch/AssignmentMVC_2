using AssignmentMVC_2.Services.Interfaces;
using AssignmentMVC_2.Temblet;
using AssignmentMVC_2.ViewModel;
using AssignmentMVC_2.ViewModel.AcountView;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AssignmentMVC_2.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signIn;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMailServices _mailServices;

        public AccountController(SignInManager<ApplicationUser> signIn, UserManager<ApplicationUser> userManager, IMailServices mailServices)
        {
            _signIn = signIn;
            _userManager = userManager;
            _mailServices = mailServices;
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(AccountViewModel model,CancellationToken ct =default)
        {
            if(!ModelState.IsValid)
            {
                ModelState.AddModelError("","You should int input date vaild");
                return View(model);

            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is null)
            {
                ModelState.AddModelError("", "Your Email or Password is not valid.");
                return View(model);
            }

            var result=  await _signIn.PasswordSignInAsync(user, model.Password, model.RememberME, true);
            if(result.Succeeded)
            {
                return RedirectToAction("Index","Home");

            }
            if(result.IsLockedOut)
            {
                ModelState.AddModelError("", "You try later Beacase your count Locked");
                return View(model);

            }
         
            
                ModelState.AddModelError("", "Your Email Or Password NOt Viald");


                return View(model);
            

          
        }
        [HttpPost,Authorize,ValidateAntiForgeryToken]
        public async Task<IActionResult> logout()
        {
            await _signIn.SignOutAsync();
            return RedirectToAction(nameof(Login));

        }

        public IActionResult AccessDenied() => View();

        public IActionResult ForgetPassword() => View();
        [HttpPost,ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model)
        {
            if(!ModelState.IsValid)
            {
                ModelState.AddModelError("","You should insert  Email vaild ");
                return View(model);
            }
            var user =await _userManager.FindByEmailAsync(model.Email);
            if (user is not null) {
                var Token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var ResentPassword = Url.Action("ResentPassword", "Account", new
                {
                    email = model.Email,
                    token = Token
                }, Request.Scheme);
                
                    await _mailServices.SendEmail(new Email
                    {
                        To = model.Email,
                        Subject = "Reset Your Password",
                        Body = ForgetPasswordTemblet.BodyHtml(user.FirstName, ResentPassword!)
                    });
              
               

                return RedirectToAction(nameof(CheckYouerBox));
            }
           return RedirectToAction(nameof(CheckYouerBox));
        }
        public IActionResult CheckYouerBox() => View();

        public IActionResult ResentPassword(string Email,string Token)
        {
            if (Email is null || Token is null) return BadRequest();
            return View(new ResetPasswordViewModelcs { Email=Email,Token=Token});
        }
        [HttpPost, ValidateAntiForgeryToken]

        public async Task<IActionResult> ResentPassword(ResetPasswordViewModelcs  model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "You should int input date vaild");
                return View(model);

            }

            var user= await  _userManager.FindByEmailAsync(model.Email);
            if (user is null) return BadRequest();
          var result=  await _userManager.ResetPasswordAsync(user,model.Token,model.NewPassword);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Password changed succssefuly";
                return RedirectToAction(nameof(Login));
            }
            foreach (var error in result.Errors)
                ModelState.AddModelError("", $"{error.Description}");
            return View(model);

            
        }


    }
}
