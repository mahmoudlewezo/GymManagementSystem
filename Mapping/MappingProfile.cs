
using AutoMapper;
using GymManagementSystem.Models;
using GymManagementSystem.ViewModels.Members;
using GymManagementSystem.ViewModels.Trainers;
using GymManagementSystem.ViewModels.Plans;
using GymManagementSystem.ViewModels.Sessions;
using GymManagementSystem.ViewModels.Memberships;

namespace GymManagementSystem.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Member
        CreateMap<MemberCreateViewModel, Member>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }))
            .ForMember(dest => dest.Photo, opt => opt.Ignore())
            .ForMember(dest => dest.JoinDate, opt => opt.Ignore())
            .ForMember(dest => dest.Memberships, opt => opt.Ignore());

        CreateMap<MemberEditViewModel, Member>()
    .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
        new Address
        {
            BuildingNumber = src.BuildingNumber,
            Street = src.Street,
            City = src.City
        }))
    .ForMember(dest => dest.Photo, opt => opt.Ignore())
    .ForMember(dest => dest.JoinDate, opt => opt.Ignore())
    .ForMember(dest => dest.Memberships, opt => opt.Ignore());

        CreateMap<Member, MemberEditViewModel>()
            .ForMember(dest => dest.BuildingNumber,
                opt => opt.MapFrom(src => src.Address.BuildingNumber))
            .ForMember(dest => dest.Street,
                opt => opt.MapFrom(src => src.Address.Street))
            .ForMember(dest => dest.City,
                opt => opt.MapFrom(src => src.Address.City))
            .ForMember(dest => dest.ExistingPhoto,
                opt => opt.MapFrom(src => src.Photo));

        // Trainer
        CreateMap<TrainerCreateViewModel, Trainer>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }))
            .ForMember(dest => dest.HireDate, opt => opt.Ignore())
            .ForMember(dest => dest.Sessions, opt => opt.Ignore());

        CreateMap<Trainer, TrainerEditViewModel>()
            .ForMember(dest => dest.BuildingNumber,
                opt => opt.MapFrom(src => src.Address.BuildingNumber))
            .ForMember(dest => dest.Street,
                opt => opt.MapFrom(src => src.Address.Street))
            .ForMember(dest => dest.City,
                opt => opt.MapFrom(src => src.Address.City));

        // Plan
        CreateMap<PlanCreateViewModel, Plan>()
            .ForMember(dest => dest.IsActive, opt => opt.Ignore())
            .ForMember(dest => dest.Memberships, opt => opt.Ignore());

        CreateMap<Plan, PlanEditViewModel>();

        // Session
        CreateMap<SessionCreateViewModel, Session>()
            .ForMember(dest => dest.Trainer, opt => opt.Ignore());

        CreateMap<Session, SessionEditViewModel>();

        // Membership
        CreateMap<MemberPlan, MembershipDetailsViewModel>()
            .ForMember(dest => dest.MemberName,
                opt => opt.MapFrom(src => src.Member.Name))
            .ForMember(dest => dest.PlanName,
                opt => opt.MapFrom(src => src.Plan.Name))
            .ForMember(dest => dest.Status,
                opt => opt.MapFrom(src => src.Status));
    }
}
