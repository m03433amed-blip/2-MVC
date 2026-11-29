using Gym_Project.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym_Project.Controllers
{
    public class PlanController : Controller
    {
        private GymDbContext Context = new GymDbContext();
        public async Task<IActionResult> Index()
        {
            var Plans = await Context.plans.ToListAsync();
            return View(Plans);
        }
    }
}
