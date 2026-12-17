using AutoMapper;
using AutoMapper.Execution;
using DemoAssign2.Enteties;
using DemoAssign2.Repositories.Interfaces;
using DemoAssign2.Services.interfaces;
using DemoAssign2.ViewModels.Members;

namespace DemoAssign2.Services.Classes
{
    public class MemberService: IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IMemberRepository memberRepository,IMapper mapper,IMembershipRepository membershipRepository,IAttachmentService attachmentService)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _membershipRepository = membershipRepository;
            _attachmentService = attachmentService;
        }
        private const string PhotoFolder = "MemberPhotos";

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var IsOldEnough = model.DateOfBirth<= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if(!IsOldEnough)
                return false;
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email, ct))
                return false;
            if (await _memberRepository.AnyAsync(m => m.Phone == model.phone, ct))
                return false;
            await using var photoStream = model.PhotoFile.OpenReadStream();
            var photo= await _attachmentService.UploadAsync(photoStream, model.PhotoFile.FileName, PhotoFolder,ct);
            if(string.IsNullOrEmpty(photo))
                return false;


            var member = _mapper.Map<Enteties.Member>(model);
            member.photo = photo;

            var result = await _memberRepository.AddAsync(member, ct) > 0;
            return result;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            var viewModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);
            return viewModels;
        }


        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(memberId, now, ct);
            if (member is null) return null;
            var viewModel = _mapper.Map<MemberDetailsViewModel>(member);
            var membership = member.MemberSubscriptions.FirstOrDefault();
            if (membership is not null)
                viewModel.MembershipStatus = membership.status;
            return viewModel;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m=>m.Id == memberId, ct: ct);
            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, tracking: true, ct: ct);
            if (member is null) return false;
            var now = DateTime.Now;
            if(await _membershipRepository.AnyAsync(m => m.MemberId == memberId && m.EndDate > now, ct))
                return false;
            var result = await _memberRepository.DeleteAsync(member, ct) > 0;
            if(result && member.photo is not null) { 
                _attachmentService.Delete(member.photo, PhotoFolder);
            }
            return result;
        }

        public async Task<bool> UpdateMemberDetailsAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id,tracking:true, ct: ct);
            if (member is null) return false;
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != id, ct))
                return false;
            if(await _memberRepository.AnyAsync(m => m.Phone == model.phone && m.Id != id, ct))
                return false;
            _mapper.Map(model, member);
            return await _memberRepository.UpdateAsync(ct) > 0;

        }

        public Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
          return  _memberRepository.GetMemberPhotoAsync(memberId, ct);
        }
    }
}
