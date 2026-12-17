using DemoAssign2.Context;
using DemoAssign2.Enteties;
using DemoAssign2.Repositories.Interfaces;
using DemoAssign2.Services.interfaces;
using DemoAssign2.ViewModels.Plans;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoAssign2.Controllers
{
    [Authorize]
    public class PlanController : Controller
    {
        private IPlanService _planService;
      

        //Di
        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }
        public async Task<IActionResult> Index()
        {
          
            var planViewModels = await _planService.GetAllPlansAsync();
            //ViewData["Bassant"] = "Bassant at Home: ";
            //ViewBag.Age = 24;
            return View(planViewModels);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct) 
        {
            var plan = await _planService.GetPlanViewModelAsync(id);
            if(plan is null)
            {
                //return NotFound();
                TempData["ErrorMessage"] = "This Plan can't be Edited.";
                return RedirectToAction(nameof(Index));
            }
          
          
            return View(plan);
        }
        [HttpPost]
        [ValidateAntiForgeryToken] //filter to prevent outsides token unless its from the app only
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel UpdatedPlan ,CancellationToken ct)
        {
            //ModelState
            if (!ModelState.IsValid) return View(UpdatedPlan);
            
          
            var result = await _planService.UpdatePlanAsync(id, UpdatedPlan, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Failed to update the plan.";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Plan Updated Successfully.";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan status  changed.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to change plan status.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
