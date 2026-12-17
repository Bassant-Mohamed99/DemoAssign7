using DemoAssign2.Enteties;
using System.Linq.Expressions;

namespace DemoAssign2.Repositories.Interfaces
{
    public interface IMembershipRepository:IGenericRepository<MemberShip>
    {
        Task<List<MemberShip>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default);
    }
}
