using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.Services.ViewModels.TranerViewModels;
using GymManagementSystem.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GymManagementSystem.PL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class TrainerController : Controller
    {
        private readonly ITreanerService treanerService;

        public TrainerController(ITreanerService treanerService)
        {
            this.treanerService = treanerService;
        }
        public async Task<IActionResult> Index(CancellationToken cn)
        {
            var trainers = await treanerService.GetAllTreanerAysnc(cn);
  
            return View(trainers);
        }

        [HttpGet]
        public IActionResult Create(int id, CancellationToken cn) => View();
        [HttpPost]
        public async Task<IActionResult> Create( CreateTranierViewModel model, CancellationToken cn)
        { 
           if(!ModelState.IsValid) return View(model);
            var result = await treanerService.CreateTrainerAysnc(model, cn);
            if (!result)
            {
               TempData["Error"] = "Failed To Added Trainer";
                
            }
            else
            {
                TempData["Success"] = "Trainer Added Successfully";
            }
            return RedirectToAction(nameof(Index));

        }
        [HttpGet]
        public async Task<IActionResult> Details(int id , CancellationToken cn) 
        {
            var result =await treanerService.GetTrainerDetailsAysnc(id,cn);
           

            return View(result);
        }
        [HttpGet]
        public async Task<IActionResult> Edits(int id , CancellationToken cn)
        {

         var result =await treanerService.TrainerToUpdateViewModelAync(id,cn);
            if (result == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        
        }
        [HttpPost]
        public async Task<IActionResult> Edits(int id ,TrainerToUpdateViewModel model ,CancellationToken cn)
        {
            if (!ModelState.IsValid) return View(model);
            var result =await treanerService.UpdateTrainerAysnc(id, model, cn);
            if (result)
                TempData["SuccessMessage"] = "Member updated successfully!";
            else
                TempData["ErrorMessage"] = "Failed to update member. Please try again.";

            return RedirectToAction(nameof(Index));


        }

    }
}
