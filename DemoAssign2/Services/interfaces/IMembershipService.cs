using DemoAssign2.ViewModels.Memberships;

namespace DemoAssign2.Services.interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
         
        Task<IEnumerable<PlanSelectViewModel>> GetPlansDropdownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMembersDropdownAsync(CancellationToken ct = default);
        Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default);
        Task<bool> CancelMembershipAsync(int membershipId, CancellationToken ct = default);

    }
}
