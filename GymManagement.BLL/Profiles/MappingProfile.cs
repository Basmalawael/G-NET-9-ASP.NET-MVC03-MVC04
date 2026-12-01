using AutoMapper;
using GymManagement.BLL.ViewModel;
using GymManagement.DAL.Models;
using Microsoft.EntityFrameworkCore.Design;
using MVC1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Profiles
{
    public class MappingProfile : Profile 
    { 
        //مقارنه 
        public MappingProfile()
        {
            // Scr // dest 

            MemberProfiles();
            SessionProfiles();
            PlanProfiles();
            TrainerProfiles();
            MemberShips();
        }
        private void MemberShips()
        {

            CreateMap<CreateMemberShipViewModel, MemberShip>();
               

            CreateMap<Plan, PlanSelectViewModel>()
            .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Name));
 


             CreateMap<GymManagement.DAL.Models.Member, MemberSelectViewModel>()
            .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Name));

            CreateMap<MemberShip, MemberShipViewModel>()
              .ForMember(dest => dest.MemberName, opt => opt.MapFrom(scr => scr.Member.Name))
              .ForMember(dest => dest.PlanName, opt => opt.MapFrom(scr => scr.Plan.Name))
               .ForMember(dest => dest.StartDate, opt => opt.MapFrom(scr => scr.CreatedAt));
        }

        private void MemberProfiles()
        {
            CreateMap<Member, MemberViewModel>()
              .ForMember(dest => dest.Address, opt => opt.MapFrom(scr => $"{scr.Address.BuldingNumber} - {scr.Address.Street} - {scr.Address.City}"))
              .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(scr => scr.DateOfBirth.ToShortDateString()));


            CreateMap<HealthRecord, HealthRecordViewModel>().ReverseMap();


            CreateMap<Member, MemberToUpdateViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(scr => scr.Address.BuldingNumber))
                .ForMember(dest => dest.City, opt => opt.MapFrom(scr => scr.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(scr => scr.Address.Street));


            CreateMap<MemberToUpdateViewModel, Member>()
                .ForMember(dest => dest.ProfilePhoto, opt => opt.Ignore())
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .AfterMap((scr, dest) =>
                {
                    dest.Address.BuldingNumber = scr.BuildingNumber;
                    dest.Address.City = scr.City;
                    dest.Address.Street = scr.Street;
                });

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(scr => new Address()
                {
                    BuldingNumber = scr.BuildingNumber,
                    City = scr.City,
                    Street = scr.Street
                }));
        }

        private void SessionProfiles()
        {
            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<Category, CategorySelectViewModel>();
            CreateMap<Session, UpdateSessionViewModel>();
            CreateMap<UpdateSessionViewModel, Session>();

            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.TrainerName , opt => opt.MapFrom(scr => scr.Trainer.Name))
                .ForMember(dest => dest.CategoryName , opt => opt.MapFrom(scr => scr.Category.CategoryName));


        }

       private void PlanProfiles()
        {
            CreateMap< Plan , PlanToUpdateViewModel>().ReverseMap();
            CreateMap<Plan, PlanViewModel>();
        }

        private void TrainerProfiles()
        {
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(scr => new Address()
                {
                    City = scr.City,
                    BuldingNumber = scr.BuildingNumber,
                    Street = scr.Street
                }));


            //---------------------------------

            CreateMap<Trainer, TrainerViewModel>();


            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(scr => $"{scr.Address.BuldingNumber} - {scr.Address.Street} - {scr.Address.City}"))
                .ForMember(dest => dest.Specialty , opt=> opt.MapFrom(scr => scr.Specialty.ToString()));


            CreateMap<Trainer, TrainerToUpateViewModel>()
                .ForMember(dest => dest.City ,opt => opt.MapFrom(scr => scr.Address.City))
                  .ForMember(dest => dest.Street, opt => opt.MapFrom(scr => scr.Address.Street))
                    .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(scr => scr.Address.BuldingNumber));

            CreateMap<TrainerToUpateViewModel, Trainer>()
                .ForMember(dest => dest.Address , opt => opt.MapFrom(scr => scr.Street))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(scr => scr.City))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(scr => scr.BuildingNumber));



        }

    }
}
