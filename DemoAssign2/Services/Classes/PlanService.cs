using DemoAssign2.Repositories.Interfaces;
using DemoAssign2.Services.interfaces;
using DemoAssign2.ViewModels.Plans;

namespace DemoAssign2.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        public PlanService( IPlanRepository planRepository, IMembershipRepository membershipRepository )
    {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync();
            return plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                DurationDays = p.DurationDays,
                Description = p.Description,
                IsActive = p.IsActive,
                PlanName = p.PlanName,
                Price = p.Price,
            }).OrderBy(p=> p.DurationDays);
        }

        public async Task<UpdatePlanViewModel?> GetPlanViewModelAsync(int PlanId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(PlanId, ct);
            if (plan is null || !plan.IsActive) return null;
            if (await _membershipRepository.AnyAsync(m => m.PlanId == PlanId && m.EndDate > DateTime.Now, ct))
            
                return null;
            
            return new UpdatePlanViewModel()
            {
                PlanName = plan.PlanName,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };

        }

       

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return false;
            if (await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct))

                return false;
            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;
            plan.Description = model.Description;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepository.UpdatedAsync(ct) > 0;

        }
        public async Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetPlanByIdAsync(planId, ct);
            if (plan is null || (await _membershipRepository.AnyAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct)))
                return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepository.UpdatedAsync(ct) > 0;

        }
    }
}
