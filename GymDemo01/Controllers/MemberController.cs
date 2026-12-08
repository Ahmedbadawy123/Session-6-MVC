using GymSystemDemo.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymSystemDemo.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;

        // Inject MemberService From The Container
        public MemberController(IMemberService memberService)
        {
            this.memberService = memberService;
        }

        #region Get All Members

        // BaseURl/Member/Index -> Get All Members
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await memberService.GetAllMembersAsync(ct);
            return View(result);
        }
        #endregion

        #region Get Member Details

        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var result = await memberService.GetMemberDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = $"Member not Found";
                return RedirectToAction("Index");
            }
            return View(result);
        }
        #endregion
    }
}
