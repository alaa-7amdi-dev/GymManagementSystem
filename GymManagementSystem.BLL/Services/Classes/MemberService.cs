using AutoMapper;
using GymManagementSystem.BLL.Services.Attachment;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.Services.ViewModels.MemberViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repository.Interfaces;
using GymManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly IAttachment attachment;

        public MemberService(IUnitOfWork unitOfWork,IMapper mapper,IAttachment attachment)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.attachment = attachment;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel create, CancellationToken cn)
        {
            var EmailExist =await unitOfWork.GetRepository<Member>().AnyAysnc(p=>p.Email==create.Email,cn);
            var PhoneExist =await unitOfWork.GetRepository<Member>().AnyAysnc(p=>p.Phone==create.Phone,cn);
            if(EmailExist || PhoneExist) return false;

            var PhotoName =await attachment.UploadAsync(create.PhotoFile.OpenReadStream() , create.PhotoFile.FileName,"MemberPhoto",cn);
            if(string.IsNullOrWhiteSpace(PhotoName)) return false;

            var Member = new Member
            {
                Name = create.Name,
                Email = create.Email,
                Phone = create.Phone,
                Gender = create.Gender,
                Address = new Address
                {
                    City = create.City,
                    Street = create.Street,
                    BuildingNumber = create.BuildingNumber
                },
                HealthRecord = new HealthRecord
                {
                    BloodType = create.HealthRecordViewModel.BloodType,
                    Height = create.HealthRecordViewModel.Height,
                    Weight = create.HealthRecordViewModel.Weight,
                    Note = create.HealthRecordViewModel.Note
                }
                
            };

            Member.Photo = PhotoName;
            unitOfWork.GetRepository<Member>().Add(Member);
            var result = await unitOfWork.SaveChangesAsync(cn);
            if (result > 0)
            {
                return true;
            }
            else
            {
            
                attachment.Delete(PhotoName, "MemberPhoto");
                return false;
            }

        }

        public async Task<bool> DeleteMemberAysnc(int memberId, CancellationToken cn = default)
        {
            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, cn);
            if(member == null) return false;

            var HavefatureBooking = await unitOfWork.GetRepository<Booking>().AnyAysnc(p=>p.MemberId==member.Id && p.Session.StartDate > DateTime.UtcNow,cn);
            if(HavefatureBooking) return false;

          unitOfWork.GetRepository<Member>().Delete(member);
            var result = await unitOfWork.SaveChangesAsync(cn);
            return result > 0;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken cn = default)
        {
           var members= await unitOfWork.GetRepository<Member>().GetAllAsync(cn:cn);
            //= mapper.Map<IEnumerable<Member>, MemberViewModel>(members);

            var result = members.Select(p => new MemberViewModel
            {
                Name = p.Name,
                Email = p.Email,
                PhoneNumber = p.Phone,
                Photo = p.Photo,
                Id = p.Id,
                Gender = p.Gender.ToString()

            });
            return result;
        }

        public async Task<MemberViewModel?> GetDetailsByIdAsync(int id, CancellationToken cn = default)
        {
            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(id, cn);
            if (member is null) return null;

            var model = new MemberViewModel
            {
                Name = member.Name,
                Email = member.Email,
                PhoneNumber = member.Phone,
                Photo = member.Photo,
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Gender = member.Gender.ToString(),
                Address = $"{member.Address.City}, {member.Address.Street}, {member.Address.BuildingNumber}"

            };
            var ActiveMemeberShip = await unitOfWork.GetRepository<MemberShip>().FirstOrDefaultAsync(p => p.Id == id && p.EndDAte > DateTime.UtcNow);
            if (ActiveMemeberShip is not null)
            {
                var activeplan = await unitOfWork.GetRepository<Plan>().GetByIdAsync(id, cn);
                if (activeplan is not null)
                {
                    model.PlanName = activeplan.Name;
                    model.MemeberShipStartDate = ActiveMemeberShip.CreatedDate.ToShortDateString();
                    model.MemeberShipEndDate = ActiveMemeberShip.EndDAte.ToShortDateString();


                }

            }
            return model;
        }

        public async Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int memberId, CancellationToken cn = default)
        {
            var record = await unitOfWork.GetRepository<HealthRecord>().FirstOrDefaultAsync(x=>x.MemberId==memberId,false,cn);
            if (record is null) return null;
            else
                return  mapper.Map<HealthRecord, HealthRecordViewModel>(record);
        }

        public async Task<MemberToUpdateViewModel?> GetMemberToUpdetaAsync(int memberId, CancellationToken cn)
        {
            var member= await unitOfWork.GetRepository<Member>().GetByIdAsync(memberId,cn);
            if (member is null) return null;
            else return new MemberToUpdateViewModel
            {
                Name = member.Name,
                Phone = member.Phone,
                Photo = member.Photo,
                City = member.Address.City,
                Street = member.Address.Street,
                BuildingNumber = member.Address.BuildingNumber,
                Email = member.Email
            };
        }

        public async Task<bool> UpdateMember(int memberId, MemberToUpdateViewModel model, CancellationToken cn = default)
        {
            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(memberId,cn);
            if(member  is null) return false;

            var EmailVaild = await unitOfWork.GetRepository<Member>().AnyAysnc(x=>x.Email==member.Email && x.Id != member.Id,cn); 
            var PhoneVaild = await unitOfWork.GetRepository<Member>().AnyAysnc(x=>x.Phone==member.Phone && x.Id != member.Id,cn); 

            if(EmailVaild || PhoneVaild) return false;

            member.Email = model.Email;
            member.Phone = model.Phone;
            member.Photo = model.Photo;
            member.Address.Street=model.Street;
            member.Address.City=model.City;
            member.Address.BuildingNumber=model.BuildingNumber;
            member.UpdatedDate= DateTime.Now;

            unitOfWork.GetRepository<Member>().Update(member);
            var result = await unitOfWork.SaveChangesAsync(cn);
            return result > 0;
               
        }
    }
}
