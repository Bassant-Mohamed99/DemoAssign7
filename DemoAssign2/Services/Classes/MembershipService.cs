using AutoMapper;
using DemoAssign2.Context;
using DemoAssign2.Enteties;
using DemoAssign2.Repositories.Interfaces;
using DemoAssign2.Services.interfaces;
using DemoAssign2.ViewModels.Memberships;
using Microsoft.VisualBasic;

namespace DemoAssign2.Services.Classes
{
    public class MembershipService: IMembershipService
    {
        private IMembershipRepository _membershipRepository;
        private IMapper _mapper;
        private readonly IPlanRepository _planRepository;
        private readonly IMemberRepository _memberRepository;

        public MembershipService(IMembershipRepository membershipRepository, IMapper mapper,IPlanRepository planRepository,IMemberRepository memberRepository)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
            _planRepository = planRepository;
            _memberRepository = memberRepository;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
           var memberships = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(m=> m.EndDate>DateTime.Now, ct: ct);
           
           return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersDropdownAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var members = await _memberRepository.GetAllAsync(ct);
            // The Create page only lists members without an active or upcoming membership.
            var current = await _membershipRepository.GetAllMembershipsWithMemberAndPlanAsync(m => m.EndDate > now, ct);
            var busyMemberIds = current.Select(m => m.MemberId).ToHashSet();
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members.Where(m => !busyMemberIds.Contains(m.Id)));
        }

        public async Task<IEnumerable<PlanSelectViewModel>> GetPlansDropdownAsync(CancellationToken ct = default)
        {
           var plans = await _planRepository.GetAllAsync(p=> p.IsActive == true, ct);
           return _mapper.Map<IEnumerable<PlanSelectViewModel>>(plans);
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            if(!await _memberRepository.AnyAsync(m=>m.Id == model.MemberId,ct))
            return false;
             var plan = await _planRepository.GetPlanByIdAsync(model.PlanId, ct);
             if(plan == null || !plan.IsActive)
             return false;

             var now = DateTime.Now;
             var startDate = model.StartDate ?? now;
             if (startDate < now.Date)
                return false;

             var latestEndDate = await _membershipRepository.GetLatestEndDateAsync(model.MemberId, now, ct);


            if (latestEndDate.HasValue && startDate < latestEndDate.Value) 
                startDate = latestEndDate.Value;

                var entity = new MemberShip
                { 
                    MemberId = model.MemberId,
                    PlanId = model.PlanId,
                    CreatedAt = now,
                    StartDate = startDate,
                    EndDate = startDate.AddDays(plan.DurationDays)
                };
            return await _membershipRepository.AddAsync(entity, ct) > 0;

        }

        public async Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var membership = await _membershipRepository.FirstOrDefaultAsync(m => m.MemberId == memberId && m.EndDate > now, tracking: true, ct: ct);
            if (membership == null)
                return false;

            membership.EndDate = now;
            int affected;
            if(membership.StartDate > now)
            {
                affected = await _membershipRepository.DeleteAsync(membership, ct);

            }
            else
            {
                membership.EndDate = now;
                membership.UpdatedAt = now;
                affected = await _membershipRepository.UpdateAsync(ct);
            }
            return affected > 0;
        }
    }
}
