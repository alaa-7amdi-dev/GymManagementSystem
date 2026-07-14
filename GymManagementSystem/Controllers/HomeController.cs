using System.Diagnostics;
using System.Threading.Tasks;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IAnalyticService analyticService;

        public HomeController(ILogger<HomeController> logger , IAnalyticService analyticService)
        {
            _logger = logger;
            this.analyticService = analyticService;
        }

        public async Task<IActionResult> Index(CancellationToken cn)
        {
          var result = await  analyticService.GetDataAsync(cn);
            return View(result);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
