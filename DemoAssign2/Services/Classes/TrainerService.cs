using AutoMapper;
using DemoAssign2.Enteties;
using DemoAssign2.Repositories.Interfaces;
using DemoAssign2.Services.interfaces;
using DemoAssign2.ViewModels.Trainers;

namespace DemoAssign2.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private const int MinimumTrainerAge = 18;

        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == trainerId, ct: ct);
            return trainer is null ? null : _mapper.Map<TrainerDetailsViewModel>(trainer);
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-MinimumTrainerAge);
            if (!isOldEnough)
                return false;
            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct))
                return false;
            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct))
                return false;

            var trainer = _mapper.Map<Trainer>(model); // HireDate is set to today by the mapping
            return await _trainerRepository.AddAsync(trainer, ct) > 0;
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == trainerId, ct: ct);
            return trainer is null ? null : _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerDetailsAsync(int id, UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == id, tracking: true, ct: ct);
            if (trainer is null) return false;
            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email && t.Id != id, ct))
                return false;
            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone && t.Id != id, ct))
                return false;

            _mapper.Map(model, trainer);
            return await _trainerRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> RemoveTrainerAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == trainerId, tracking: true, ct: ct);
            if (trainer is null) return false;
            // Sessions use DeleteBehavior.Restrict, so any session (past or upcoming) blocks the delete.
            if (await _trainerRepository.HasAnySessionsAsync(trainerId, ct))
                return false;
            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
        }
    }
}
