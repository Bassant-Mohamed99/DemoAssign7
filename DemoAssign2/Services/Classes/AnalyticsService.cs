using DemoAssign2.Enteties;
using DemoAssign2.Repositories.Interfaces;
using DemoAssign2.Services.interfaces;
using DemoAssign2.ViewModels.Analytics;

namespace DemoAssign2.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IGenericRepository<Member> _memberRepository;
        private readonly IGenericRepository<Trainer> _trainerRepository;
        private readonly IGenericRepository<Session> _sessionRepository;
        private readonly IPlanRepository _planRepository;
        public AnalyticsService(IGenericRepository<Member> memberRepository, IGenericRepository<Trainer> trainerRepository, IGenericRepository<Session> sessionRepository, IPlanRepository planRepository)
        {
            _memberRepository = memberRepository;
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _planRepository = planRepository;
        }
        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var activePlans= await _planRepository.GetAllAsync(p => p.IsActive, ct);
            return new AnalyticsViewModel
            {
                TotalMembers = await _memberRepository.CountAsync(ct: ct),
                ActiveMembers = await _memberRepository.CountAsync(m => m.MemberSubscriptions.Any(s => s.StartDate <= now && s.EndDate >= now), ct),
                TotalTrainers = await _trainerRepository.CountAsync(ct: ct),
                ActivePlans = activePlans.Count(),
                UpcomingSessions = await _sessionRepository.CountAsync(s => s.StartDate > now, ct),
                OngoingSessions = await _sessionRepository.CountAsync(s => s.StartDate <= now && s.EndDate > now, ct),
                CompletedSessions = await _sessionRepository.CountAsync(s => s.EndDate <= now, ct)
            };

        }
    }
}
