using DemoAssign2.Context;
using DemoAssign2.Enteties;
using DemoAssign2.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace DemoAssign2.Repositories.Classes
{
    public class MemberRepository:GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _dbcontext;

        public MemberRepository(GymDbContext dbcontext):base(dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return _set.AsNoTracking().Where(m => m.Id == memberId).Select(m => m.photo).FirstOrDefaultAsync(ct);
        }

        public async Task<Member?> GetMemberWithCurrentOrUpcomingMembershipAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbcontext.Members
                .AsNoTracking()
                .Include(m => m.MemberSubscriptions
                    .Where(ms => ms.EndDate > now)
                    .OrderBy(ms => ms.StartDate)
                    .Take(1))
                    .ThenInclude(ms => ms.Plan)
                .FirstOrDefaultAsync(m => m.Id == memberId, ct);
        }

       
    }
}
