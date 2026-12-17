using DemoAssign2.Enteties;
using System.Linq.Expressions;

namespace DemoAssign2.Repositories.Interfaces
{
    public interface IMemberRepository:IGenericRepository<Member>
    {

        Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default);
        
        Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default);
    }

}
