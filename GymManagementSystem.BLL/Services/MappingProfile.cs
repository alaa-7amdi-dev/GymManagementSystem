using AutoMapper;
using AutoMapper.Execution;
using GymManagementSystem.BLL.Services.ViewModels.MemberViewModels;
using GymManagementSystem.BLL.Services.ViewModels.SessionViewModels;
using GymManagementSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapSession();


            //CreateMap<Member, MemberViewModel>().ForMember(des=>des.Address,op=>op.MapFrom(src=>$"{}"));
        }

        private void MapMember()
        {
            CreateMap<HealthRecord, HealthRecordViewModel>()
                .ForMember(dest => dest.Height, opt => opt.MapFrom(src => src.Height))
                .ForMember(dest => dest.Weight, opt => opt.MapFrom(src => src.Weight))
                .ForMember(dest => dest.BloodType, opt => opt.MapFrom(src => src.BloodType))
                .ForMember(dest => dest.Note, opt => opt.MapFrom(src => src.Note)); ;
        }
        private void MapSession() 
        {
            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Trainer, TrainerDropDownViewModel>();
            CreateMap<Category, CategoryDropDowenViewModel>();
            CreateMap<Session, SessionViewModel>()
                .ForMember(des=>des.CategoryName , op=>op.MapFrom(sour=>sour.Category.CategoryName))
                .ForMember(des=>des.CategoryName , op=>op.MapFrom(sour=>sour.Trainer.Name));

            CreateMap<Session , UpdateSessionViewModel>().ReverseMap();
        }
    }
}
