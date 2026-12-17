using DemoAssign2.ViewModels.Sessions;

namespace DemoAssign2.Services.interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);
        Task<SessionDetailsViewModel?> GetSessionDetailsAsync(int sessionId, CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersDropdownAsync(CancellationToken ct = default);
        Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default);

        // Returns null if the session doesn't exist or has already started.
        Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int sessionId, CancellationToken ct = default);
        Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default);
        Task<bool> RemoveSessionAsync(int sessionId, CancellationToken ct = default);
    }
}
