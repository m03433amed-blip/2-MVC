using Gym_Project.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Project.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            this.membershipService = membershipService;
        }

        #region Get All Memberships
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberships = await membershipService.GetAllMembershipAsync(ct);
            return View(memberships);
        }

        #endregion
    }
}
