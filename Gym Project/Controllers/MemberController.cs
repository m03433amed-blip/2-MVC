using Gym_Project.Services.Interfaces;
using Gym_Project.ViewModel.Member;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Project.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;

        public MemberController(IMemberService memberService)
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

        #region GetMemberDetails
        public async Task<IActionResult> Details(int id , CancellationToken ct = default)
        {
            var result =  await memberService.GetMemberDetailsAsync(id,ct);
            if (result is null) 
            { 
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);

        }
        #endregion

        #region Create Member 
        // Show Member Registration Form 
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel newMember , CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(newMember);
                        
            var result = await memberService.AddAsync(newMember , ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty , "Failed to create member");
                return View(newMember);
            }
            TempData["SuccessMessage"] = "Member Created Successfully";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Update member
        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
            var member = await memberService.GetMemberToUpdateAsync(id,ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(int id , UpdateMemberViewModel updateMember , CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(updateMember);
            var result = await memberService.UpdateMemberAsync(id, updateMember , ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update member");
                return View(updateMember);
            }
            TempData["SuccessMessage"] = "Member Updated Successfuly";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete member
        [HttpGet]
        public async Task<IActionResult> Delete(int id , CancellationToken ct = default)
        {
            var memberVM = await memberService.GetMemberDetailsAsync(id,ct);
            if (memberVM is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(memberVM);
        }


        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed (int id , CancellationToken ct = default)
        {
            var result = await memberService.DeleteMemberAsync(id, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Member deleted Successfuly";
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot Delete this member";

            }
            return RedirectToAction(nameof(Index));
        }
        #endregion
    }
}
