using Gym_Project.Contexts;
using Gym_Project.Entities;
using Gym_Project.Reposotries.Classes;
using Gym_Project.Reposotries.Interfaces;
using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModel.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym_Project.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService planService;

        public PlanController(IPlanService PlanService)
        {
            planService = PlanService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var PlanVM = await planService.GetAllAsync(ct);
            return View(PlanVM);
        }

        #region Edit Actions
        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
            var PlanVM = await planService.GetPlanToUpdateAsync(id , ct);
            if (PlanVM is null)
            {
                TempData["ErrorMessage"] = "This Plan cannot be updated !";
                return RedirectToAction(nameof(Index));
            }
            return View(PlanVM);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id , EditPlanViewModel plan , CancellationToken ct)
        {

            if (!ModelState.IsValid) return View(plan);

            var result = await planService.updatePlanAsync(id, plan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                return View(plan);
            }

            // Model Error 
            ModelState.AddModelError(string.Empty , "Failed to Update Plan, try again Late...");
            return View(plan);
        }
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id , CancellationToken ct =default)
        {
            var result = await planService.ToggleActivationAsync(id , ct);
            if (result)
                TempData["SuccessMessage"] = "Plan Status Changed successfuly"; 
            else
                TempData["ErrorMessage"] = "Failed to Change Plan status";

            return RedirectToAction(nameof(Index));

        }
        #endregion
    }
}
