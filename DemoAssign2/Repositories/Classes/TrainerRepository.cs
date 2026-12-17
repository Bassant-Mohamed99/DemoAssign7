using DemoAssign2.Context;
using DemoAssign2.Enteties;
using DemoAssign2.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DemoAssign2.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        public TrainerRepository(GymDbContext dbcontext) : base(dbcontext)
        {
        }

        public async Task<bool> HasAnySessionsAsync(int trainerId, CancellationToken ct = default)
        {
            return await _dbcontext.Sessions.AnyAsync(s => s.TrainerId == trainerId, ct);
        }
    }
}
