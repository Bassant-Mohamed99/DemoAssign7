using DemoAssign2.Services.interfaces;
using DemoAssign2.ViewModels.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DemoAssign2.Controllers
{
    [Authorize]
    public class MemberController:Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;

        public MemberController(IMemberService memberService,IAttachmentService attachmentService)
        {
            _memberService= memberService;
            _attachmentService = attachmentService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }
        public async Task <IActionResult> Details(int id , CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task< IActionResult>Create(CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var result = await _memberService.CreateMemberAsync(model, ct);
            if (! result)
            {
                ModelState.AddModelError(string.Empty, "A member with this email or phone number exists or is not old enough");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member created successfully";
            return RedirectToAction(nameof(Index));
      
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
           var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _memberService.UpdateMemberDetailsAsync(id, model, ct);
            if(!result)
            {
                ModelState.AddModelError(string.Empty, "No changes were saved");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member updated successfully";
            return RedirectToAction(nameof(Index));


        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
        var result = await _memberService.RemoveMemberAsync(id, ct);
            if (result)

                TempData["SuccessMessage"] = "Member deleted successfully";

            else
                TempData["ErrorMessage"] = "Member could not be deleted. It may have an active membership.";
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Picture(int id, CancellationToken ct)
        {
            var photo = await _memberService.GetMemberPhotoAsync(id, ct);
            if (string.IsNullOrEmpty(photo)) return NotFound();
            var file =_attachmentService.GetFile(photo, "MemberPhotos");
            if (file is null) return NotFound();
            return File(file.Value.Stream, file.Value.ContentType);

        }

    }
}
