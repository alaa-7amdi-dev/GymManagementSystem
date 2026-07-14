using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.Services.ViewModels.SessionViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NuGet.Protocol;
using System.Threading.Tasks;

namespace GymManagementSystem.PL.Controllers
{
    [Authorize]
    public class SessionsController : Controller
    {
        private readonly ISessionService sessionService;

        public SessionsController(ISessionService sessionService)
        {
            this.sessionService = sessionService;
        }
        public async Task<IActionResult> Index(CancellationToken cn = default)
        {
            var result = await sessionService.GetAllSessionAysnc(cn);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
             await AvoidRepet();
             return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model , CancellationToken cn )
        {
            if(!ModelState.IsValid)
            {
                await AvoidRepet();
                return View(model);
            }

            var result = await sessionService.CreateSessionAsync(model, cn);

            if (result.success)
            {
                TempData["SuccessMessage"] = "Session created successfully.";
                return RedirectToAction("Index");
            }
            else 
            {
                TempData["ErrorMessage"] = result.error;
                return View(model);
            }

            
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id , CancellationToken cn)
        { 
          var result = await sessionService.GetSessionByIDAsync(id, cn);
            if (result.success)
            {
                return View(result.value);
            
            }
            else
            {
                TempData["ErrorMessage"] = result.error;
                return RedirectToAction(nameof(Index));
            }

        }
        private async Task AvoidRepet()
        {
            ViewBag.Trainers = new SelectList( await sessionService.trainerDropDowenAsync(), "Id", "Name");
            ViewBag.Categories = new SelectList(await sessionService.categoryDropDowenAsync(), "Id", "CategoryName");

        }

        [HttpGet]
        public async Task<IActionResult> Update(int id, CancellationToken cn) 
        {
            var result = await sessionService.GetSessionToUpdateAsync(id, cn);
            if (result.success)
            {
                await AvoidRepet();
                return View(result.value);
            }
            else
            {
                TempData["ErrorMessage"] = result.error;
                return RedirectToAction(nameof(Index));
            }

        }
        [HttpPost]
        public async Task<IActionResult> Update(int id, UpdateSessionViewModel model, CancellationToken cn)
        {
            if (!ModelState.IsValid)
            {
                await AvoidRepet();
                View(model);

            }

            var result = await sessionService.UpdateSessionAsync(id, model, cn);

            if (result.success)
            {
                TempData["SuccessMessage"] = "Session Update Successfuly";
                return RedirectToAction(nameof(Index));
            }
            else 
            {
                TempData["ErrorMessage"] = result.error;
                await AvoidRepet();
                return View(model);
            }


        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id) 
        {
            var result = await sessionService.GetSessionByIDAsync(id);
            if (result.success)
            {
                return View(result.value);
            }
            else
            {
                TempData["ErrorMessage"] = result.error;
                return RedirectToAction(nameof(Index));

            }

        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id , CancellationToken cn) 
        {
          
            var result = await sessionService.DeleteSessionAsync(id , cn);

            TempData[result.success ? "SuccessMessage" : "ErrorMessage"] = result.success ? "SessionDelete" : result.error;
            return RedirectToAction(nameof(Index));
        
        }

    }
}
