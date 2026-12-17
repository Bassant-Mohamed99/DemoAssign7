using DemoAssign2.Context;
using DemoAssign2.Enteties;
using DemoAssign2.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DemoAssign2.Repositories.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        public SessionRepository(GymDbContext dbcontext) : base(dbcontext)
        {
        }

        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(CancellationToken ct = default)
        {
            return await _dbcontext.Sessions
                .AsNoTracking()
                .Include(s => s.Trainer)
                .OrderByDescending(s => s.StartDate)
                .ToListAsync(ct);
        }

        public async Task<Session?> GetSessionWithTrainerAsync(int sessionId, CancellationToken ct = default)
        {
            return await _dbcontext.Sessions
                .AsNoTracking()
                .Include(s => s.Trainer)
                .FirstOrDefaultAsync(s => s.Id == sessionId, ct);
        }

        public async Task<bool> HasTrainerConflictAsync(int trainerId, DateTime start, DateTime end, int? excludeSessionId = null, CancellationToken ct = default)
        {
            return await _dbcontext.Sessions.AnyAsync(s =>
                s.TrainerId == trainerId
                && s.StartDate < end
                && s.EndDate > start
                && (excludeSessionId == null || s.Id != excludeSessionId), ct);
        }
    }
}
