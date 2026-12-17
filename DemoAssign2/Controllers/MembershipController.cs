using DemoAssign2.Services.interfaces;
using DemoAssign2.ViewModels.Memberships;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DemoAssign2.Controllers
{
    [Authorize]
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }
        public async Task<IActionResult> Index(CancellationToken ct )
        {
            var memberships = await _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }
        [HttpGet]
        public async Task<IActionResult> Create(int? memberId,CancellationToken ct)
        {
           await PopulateDropdownsAsync(ct);
            return View(new CreateMembershipViewModel() { MemberId = memberId ?? 0,StartDate=DateTime.Today });
        }
        private async Task PopulateDropdownsAsync( CancellationToken ct)
        {
           ViewBag.Plans = new SelectList(await _membershipService.GetPlansDropdownAsync(ct), "Id", "Name");
           ViewBag.Members = new SelectList(await _membershipService.GetMembersDropdownAsync(ct), "Id", "Name");

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(ct);
                return View(model);
            }
            var result = await _membershipService.CreateMembershipAsync(model, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership created successfully.";
                return RedirectToAction(nameof(Index));
            }

            else
            {
                ModelState.AddModelError(string.Empty, "can not create this membership.");
                await PopulateDropdownsAsync(ct);
                return View(model);
            }


        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int memberId, CancellationToken ct)
        {
            var result = await _membershipService.CancelMembershipAsync(memberId, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership canceled successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "can not cancel this membership.";
            }
            return RedirectToAction(nameof(Index));

        }



    }
}
