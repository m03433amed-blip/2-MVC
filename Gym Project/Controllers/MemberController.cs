using Gym_Project.Services.Classes;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Project.Controllers
{
    public class MemberController : Controller
    {
        private readonly MemberService memberService;

        public MemberController(MemberService memberService)
        {
            this.memberService = memberService;
        }
        #region GetAllMembers
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await memberService.GetAllMemberAsync(ct);
            return View(result);
        }
        #endregion
    }
}
