using DemoAssign2.Services.interfaces;
using DemoAssign2.ViewModels.Sessions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DemoAssign2.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await PopulateTrainersAsync(ct);
            // Pre-fill the next full hour so the date pickers don't start at year 0001.
            var start = DateTime.Today.AddHours(DateTime.Now.Hour + 1);
            return View(new CreateSessionViewModel { StartDate = start, EndDate = start.AddHours(1), Capacity = 10 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateTrainersAsync(ct);
                return View(model);
            }
            var result = await _sessionService.CreateSessionAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "The session could not be scheduled. The trainer may already have a session at that time.");
                await PopulateTrainersAsync(ct);
                return View(model);
            }
            TempData["SuccessMessage"] = "Session scheduled successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found, or it has already started and can't be edited.";
                return RedirectToAction(nameof(Index));
            }
            await PopulateTrainersAsync(ct);
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateTrainersAsync(ct);
                return View(model);
            }
            var result = await _sessionService.UpdateSessionAsync(id, model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "No changes were saved. The session may have already started, or the trainer already has a session at that time.");
                await PopulateTrainersAsync(ct);
                return View(model);
            }
            TempData["SuccessMessage"] = "Session updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction(nameof(Index));
            }
            if (session.Status != "Upcoming")
            {
                TempData["ErrorMessage"] = "Only upcoming sessions can be deleted.";
                return RedirectToAction(nameof(Details), new { id });
            }
            return View(session);
        }

        // The Delete view posts to asp-action="DeleteConfirmed", so this action keeps its own name.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _sessionService.RemoveSessionAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Session deleted successfully";
            else
                TempData["ErrorMessage"] = "Session could not be deleted. It may not exist or has already started.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateTrainersAsync(CancellationToken ct)
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersDropdownAsync(ct), "Id", "Name");
        }
    }
}
