using DemoAssign2.Context;
using DemoAssign2.Enteties;
using DemoAssign2.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DemoAssign2.Repositories.Classes
{
    public class MembershipRepository :GenericRepository<MemberShip>, IMembershipRepository

    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<MemberShip>> GetAllMembershipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _dbContext.Memberships.AsNoTracking().Include(m => m.Member).Include(p => p.Plan);
            if (predicate != null)
            {
                query = query.Where(predicate);
            }
            return await query.OrderBy(m => m.StartDate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Memberships
                .Where(m => m.MemberId == memberId && m.EndDate > now)
                .MaxAsync(m => (DateTime?)m.EndDate, ct);
        }
    }
}
