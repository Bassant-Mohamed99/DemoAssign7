using DemoAssign2.Enteties;

namespace DemoAssign2.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(CancellationToken ct = default);
        Task<Session?> GetSessionWithTrainerAsync(int sessionId, CancellationToken ct = default);

        // True if the trainer already has a session overlapping [start, end).
        // Pass excludeSessionId when editing so a session doesn't clash with itself.
        Task<bool> HasTrainerConflictAsync(int trainerId, DateTime start, DateTime end, int? excludeSessionId = null, CancellationToken ct = default);
    }
}
