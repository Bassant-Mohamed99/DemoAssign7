using DemoAssign2.ViewModels.Plans;

namespace DemoAssign2.Services.interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct= default);
        Task<UpdatePlanViewModel?> GetPlanViewModelAsync(int PlanId, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default);
        Task<bool>ToggleActivationAsync(int id, CancellationToken ct = default);
    }
}
