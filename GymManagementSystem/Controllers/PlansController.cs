using GymManagementSystem.DbContext;
using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using GymManagementSystem.DAL.Repository.Interfaces;
using GymManagementSystem.DAL.Repository.Classes;

namespace GymManagementSystem.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanRepository planRepository;
        public PlansController(IPlanRepository planRepository)
        {
           this.planRepository = planRepository;
        }
        public async Task<IActionResult> Index(CancellationToken cn)
        {
            var plans = await planRepository.GetAllPlanAsync(cn : cn);
            return View(plans);
        }
        public async Task<IActionResult> Details(int id,CancellationToken cn)
        {
            var plan = await planRepository.GetPlanByIdAsync(id ,cn);

            if (plan is null)
                return RedirectToAction(nameof(Index));
            return View(plan);


        }
    }
}
