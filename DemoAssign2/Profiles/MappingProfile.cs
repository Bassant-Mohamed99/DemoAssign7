using AutoMapper;
using DemoAssign2.Enteties;
using DemoAssign2.ViewModels.Members;
using DemoAssign2.ViewModels.Memberships;
using DemoAssign2.ViewModels.Sessions;
using DemoAssign2.ViewModels.Trainers;
using Microsoft.IdentityModel.Tokens;

namespace DemoAssign2.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapTrainer();
            MapSession();
            MapMembership();
        }
        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
               .ForMember(d => d.PlanName, o => o.MapFrom(s => s.MemberSubscriptions.Select(mp => mp.Plan.PlanName).FirstOrDefault()))
               .ForMember(d => d.MembershipStartDate,
               o => o.MapFrom(s => s.MemberSubscriptions.Any()
               ? s.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
               .ForMember(d => d.MembershipEndDate,
               o => o.MapFrom(s => s.MemberSubscriptions.Any()
               ? s.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
               .ForMember(d => d.MembershipStatus, o => o.Ignore());
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address,opt => opt.MapFrom(src=> new Address{
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street
                }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));


            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(dest => dest.Name, opt => opt.Ignore()).
            
                AfterMap((src, dest) =>
            
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.UpdatedAt = DateTime.Now;
            
                });

            


        }

        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Specialties.ToString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Specialties.ToString()))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToString("d MMM yyyy")));

            // HireDate is always "today" for a new trainer.
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.HireDate, opt => opt.MapFrom(_ => DateTime.Now))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street
                }));

            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));

            // Name is read-only on edit, so it is never copied back.
            CreateMap<UpdateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.UpdatedAt = DateTime.Now;
                });
        }

        private void MapSession()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
                .ForMember(dest => dest.TimeRangeDisplay, opt => opt.MapFrom(src => FormatTimeRange(src.StartDate, src.EndDate)))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => GetSessionStatus(src.StartDate, src.EndDate)));

            CreateMap<Session, SessionDetailsViewModel>()
                .IncludeBase<Session, SessionViewModel>()
                .ForMember(dest => dest.Duration, opt => opt.MapFrom(src => src.EndDate - src.StartDate));

            CreateMap<Trainer, TrainerSelectListViewModel>();

            CreateMap<CreateSessionViewModel, Session>();

            CreateMap<Session, UpdateSessionViewModel>();

            CreateMap<UpdateSessionViewModel, Session>()
                .AfterMap((src, dest) => dest.UpdatedAt = DateTime.Now);
        }

        // Status is worked out from the dates, so it can never go stale in the database.
        private static string GetSessionStatus(DateTime start, DateTime end)
        {
            var now = DateTime.Now;
            if (start > now) return "Upcoming";
            if (end > now) return "Ongoing";
            return "Completed";
        }

        private static string FormatTimeRange(DateTime start, DateTime end)
        {
            return start.Date == end.Date
                ? $"{start:hh:mm tt} - {end:hh:mm tt}"
                : $"{start:d MMM, hh:mm tt} - {end:d MMM, hh:mm tt}";
        }

        private void MapMembership()
        {
            CreateMap<MemberShip, MembershipViewModel>()

                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.PlanName))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.status));
            CreateMap<Member, MemberSelectListViewModel>();
            // The entity property is PlanName but the dropdown model calls it Name, so it must be mapped by hand.
            CreateMap<Plans, PlanSelectViewModel>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.PlanName));
             
        }
    }

}
