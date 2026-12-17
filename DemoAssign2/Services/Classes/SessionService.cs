using AutoMapper;
using DemoAssign2.Enteties;
using DemoAssign2.Repositories.Interfaces;
using DemoAssign2.Services.interfaces;
using DemoAssign2.ViewModels.Sessions;

namespace DemoAssign2.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public SessionService(ISessionRepository sessionRepository, ITrainerRepository trainerRepository, IMapper mapper)
        {
            _sessionRepository = sessionRepository;
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetAllSessionsWithTrainerAsync(ct);
            return _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
        }

        public async Task<SessionDetailsViewModel?> GetSessionDetailsAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetSessionWithTrainerAsync(sessionId, ct);
            return session is null ? null : _mapper.Map<SessionDetailsViewModel>(session);
        }

        public async Task<IEnumerable<TrainerSelectListViewModel>> GetTrainersDropdownAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerSelectListViewModel>>(trainers.OrderBy(t => t.Name));
        }

        public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (model.StartDate <= DateTime.Now || model.EndDate <= model.StartDate)
                return false;
            if (!await _trainerRepository.AnyAsync(t => t.Id == model.TrainerId, ct))
                return false;
            // A trainer can't run two sessions at the same time.
            if (await _sessionRepository.HasTrainerConflictAsync(model.TrainerId, model.StartDate, model.EndDate, ct: ct))
                return false;

            var session = _mapper.Map<Session>(model);
            return await _sessionRepository.AddAsync(session, ct) > 0;
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == sessionId, ct: ct);
            if (session is null || session.StartDate <= DateTime.Now) return null;
            return _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<bool> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == id, tracking: true, ct: ct);
            // Only sessions that haven't started yet can be changed.
            if (session is null || session.StartDate <= DateTime.Now) return false;

            if (model.StartDate <= DateTime.Now || model.EndDate <= model.StartDate)
                return false;
            if (!await _trainerRepository.AnyAsync(t => t.Id == model.TrainerId, ct))
                return false;
            if (await _sessionRepository.HasTrainerConflictAsync(model.TrainerId, model.StartDate, model.EndDate, excludeSessionId: id, ct: ct))
                return false;

            _mapper.Map(model, session);
            return await _sessionRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> RemoveSessionAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefaultAsync(s => s.Id == sessionId, tracking: true, ct: ct);
            // Only upcoming sessions can be deleted; started or finished ones stay as history.
            if (session is null || session.StartDate <= DateTime.Now) return false;
            return await _sessionRepository.DeleteAsync(session, ct) > 0;
        }
    }
}
