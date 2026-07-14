using GymManagementSystem.BLL.Services.Attachment;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.Services.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GymManagementSystem.PL.Controllers
{
    [Authorize(Roles ="SuperAdmin")]
    public class MembersController : Controller
    {
        private readonly IMemberService memberService;
        private readonly IAttachment attachment;

        public MembersController(IMemberService memberService , IAttachment attachment)
        {
            this.memberService = memberService;
            this.attachment = attachment;
        }
        public async Task<IActionResult> Index(CancellationToken cn)
        {
            var members=await memberService.GetAllMembersAsync(cn);

            return View(members);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Pictures(int id , CancellationToken cn) 
        {
            var member =await memberService.GetDetailsByIdAsync(id , cn);
            if (member is null || string.IsNullOrWhiteSpace(member.Photo)) return NotFound();
            var result = attachment.GetAttachment(member.Photo, "MemberPhoto");
            if (result is null) return NotFound();
            return File(result.Value.stream ,result.Value.ContantType);

        }
        [HttpPost]

        public async Task<IActionResult> CreateMember(CreateMemberViewModel model , CancellationToken cn)
        { 
            if(!ModelState.IsValid) return View(nameof(Create),model);
            var result = await memberService.CreateMemberAsync(model,cn);

            if(result)
                TempData["SuccessMessage"] = "Member created successfully!";
            else
                TempData["ErrorMessage"] = "Failed to create member. Please try again.";
            return RedirectToAction(nameof(Index));


        }

        public IActionResult Details(int id , CancellationToken cn) 
        {
            var member = memberService.GetDetailsByIdAsync(id, cn).Result;
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);


        }
        public async Task<IActionResult> Healthrecord(int id, CancellationToken cn)
        {
            var result = await memberService.GetMemberHealthRecordAsync(id,cn);

            if (result == null) 
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        
        }

        public async Task<IActionResult> EditMember([FromRoute]int Id, CancellationToken cn = default)
        {
            var member = await memberService.GetMemberToUpdetaAsync(Id, cn);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);

        }
        [HttpPost]
        public async Task<IActionResult> EditMember(int Id,MemberToUpdateViewModel model, CancellationToken cn = default)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await memberService.UpdateMember(Id , model,cn);
            if(result)
                TempData["SuccessMessage"]= "Member updated successfully!";
            else
                TempData["ErrorMessage"] = "Failed to update member. Please try again.";

            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Delete(int id , CancellationToken cn)
        {
            var member =await memberService.GetDetailsByIdAsync(id, cn);
            if (member is null)
            { 
               TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }

            return View();
        
        }
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken cn) 
        {
            var result = await memberService.DeleteMemberAysnc(id, cn);
            if (result)
                TempData["SuccessMessage"] = "Member deleted successfully!";
            else
                TempData["ErrorMessage"] = "Failed to delete member. Please try again.";
            return RedirectToAction(nameof(Index));

        }








    }
}
