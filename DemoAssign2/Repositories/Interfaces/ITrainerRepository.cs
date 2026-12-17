using DemoAssign2.Enteties;

namespace DemoAssign2.Repositories.Interfaces
{
    public interface ITrainerRepository : IGenericRepository<Trainer>
    {
        // True if the trainer has any session on record, past or upcoming.
        Task<bool> HasAnySessionsAsync(int trainerId, CancellationToken ct = default);
    }
}
