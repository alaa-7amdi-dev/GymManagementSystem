using GymManagementSystem.BLL.Services.ViewModels.LoginViewModels;
using GymManagementSystem.Controllers;
using GymManagementSystem.DAL.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GymManagementSystem.PL.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUsers> userManager;
        private readonly SignInManager<ApplicationUsers> signInManager;

        public AccountController(UserManager<ApplicationUsers> userManager, SignInManager<ApplicationUsers> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, CancellationToken cn)
        {

            if (!ModelState.IsValid) return View(model);
            var user = await userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("Invaild", "Password Or Email Invaild ");
                return View(model);

            }
            var result = await signInManager.PasswordSignInAsync(user, model.PassWord, model.RmemberMe, false);

            if (result.Succeeded)
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
            else if (result.IsLockedOut)
            {

                ModelState.AddModelError("Invaild", "this is Email Is LockOut , Try LATER ");
                return View(model);

            }
            else
            {
                ModelState.AddModelError("Invaild", "Password Or Email Invaild ");
                return View(model);
            }



        }
        [HttpPost]
        [Authorize]
        public IActionResult LogOut()
        {
            signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));

        }

        [HttpGet]
        public IActionResult AccessDenied() 
        {
        
            return View();
        }
    }
}
