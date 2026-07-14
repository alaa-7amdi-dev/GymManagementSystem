using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.Services.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GymManagementSystem.PL.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private readonly IPlanService planService;

        public PlanController(IPlanService planService)
        {
            this.planService = planService;
        }
        public async Task<IActionResult> Index()
        {
            var plan = await planService.GetAllPlansAsync();
            return View(plan);
        }
        public async Task<IActionResult> Details(int id,CancellationToken cn) 
        { 
            var plan = await planService.GetPlanByIdAsync(id, cn);
            if (plan == null)
            { 
                TempData["ErrorMessage"] = "Plan not found.";
                return RedirectToAction("Index");
            }
            return View(plan);


        }
        [HttpGet]
        public async Task<IActionResult> Edits(int id , CancellationToken  cn) 
        {
            var plan = await planService.GetPlanToUpdateaysnc(id, cn);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan not found.";
                return RedirectToAction("Index");
            }
            return View(plan);


        }
        [HttpPost]
        public async Task<IActionResult> Edits(int id , UpdatePlanViewModel model ,CancellationToken cn)
        { 
            if(!ModelState.IsValid) return View(model);

            var result = await planService.UpdatePlanAsync(id, model, cn);
            if (result == false)
            {
                TempData["ErrorMessage"] = "Failed to update the plan. It may not exist or has active memberships.";
               
            }
            else 
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
            }

                return RedirectToAction("Index");


        }
        [HttpPost]
        public async Task<IActionResult> Activate(int id, CancellationToken cn) 
        {

            var result =await planService.ToggeleActivationAysnc(id, cn);
            if (result == false)
            {
                TempData["ErrorMessage"] = "Erorr to Update";
            }
            else
            {
                TempData["SuccessMessage"] = "Actvity updated successfully.";

            }
            return RedirectToAction(nameof(Index));



        
        
        }
    }
}
