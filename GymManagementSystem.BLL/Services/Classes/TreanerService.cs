using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.Services.ViewModels.TranerViewModels;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class TreanerService : ITreanerService
    {
        
        private readonly IUnitOfWork unitOfWork;

        public TreanerService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<bool> CreateTrainerAysnc(CreateTranierViewModel model, CancellationToken cn = default)
        {
            var  PhoneVaild =await unitOfWork.GetRepository<Trainer>().AnyAysnc(x => x.Phone == model.Phone, cn);
            var EmailVaild =await unitOfWork.GetRepository<Trainer>().AnyAysnc(x => x.Email == model.Email, cn);
            if (PhoneVaild || EmailVaild) return false;

            var trainer = new Trainer
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                Specialty = model.Specialty,
                DateOfBirth =model.DateOfBirth,
                Address = new Address
                {
                    Street = model.Street,
                    BuildingNumber = model.BuildingNumber,
                    City = model.City
                }
            };
            unitOfWork.GetRepository<Trainer>().Add(trainer);
            var result = await unitOfWork.SaveChangesAsync(cn);
            return result > 0;
        }

        public async Task<IEnumerable<TranerViewModel>> GetAllTreanerAysnc(CancellationToken cn)
        {
            var trainer = await unitOfWork.GetRepository<Trainer>().GetAllAsync(cn: cn);
            return trainer.Select(x => new TranerViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Phone = x.Phone,
                Specialties = x.Specialty.ToString()


            });
        }

        public async Task<TranerViewModel> GetTrainerDetailsAysnc(int trainerId, CancellationToken cn = default)
        {
            var traner =await unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId, cn);
            if (traner == null)
                return null;
            return new TranerViewModel
            {
                
                Name = traner.Name,
                Email = traner.Email,
                Phone = traner.Phone,
                Specialties = traner.Specialty.ToString(),
                DateOfBirth = traner.DateOfBirth.ToString("dd/MM/yyyy"),
                Adress = $"{traner.Address.Street} {traner.Address.BuildingNumber} {traner.Address.City}",
            };
        }

        public async Task<bool> RemoveTrainerAysnc(int trainerId, CancellationToken cn = default)
        {
            var trainer =await unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId, cn);
            if (trainer == null)
                return false;
            var hasSessions = await unitOfWork.GetRepository<Session>().AnyAysnc(x => x.TrainerId == trainerId && x.StartDate > DateTime.UtcNow, cn);
            if (hasSessions) return false;

            unitOfWork.GetRepository<Trainer>().Delete(trainer);
                var result = await unitOfWork.SaveChangesAsync(cn);
            return result > 0;
        }

        public async Task<TrainerToUpdateViewModel> TrainerToUpdateViewModelAync(int trainerId, CancellationToken cn = default)
        {
            var trainer = await unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId,cn);
            if (trainer == null)
                return null;
            return new TrainerToUpdateViewModel
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Specialty = trainer.Specialty, 
                Street = trainer.Address.Street,
                BuildingNumber = trainer.Address.BuildingNumber.ToString(),
                City = trainer.Address.City

            };
        }

        public async Task<bool> UpdateTrainerAysnc(int trainerId, TrainerToUpdateViewModel model, CancellationToken cn = default)
        {
            var trainer =await unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId, cn);
            if (trainer == null)
                return false;
            var PhoneVaild = await unitOfWork.GetRepository<Trainer>().AnyAysnc(x => x.Phone == model.Phone, cn);
            var EmailVaild = await unitOfWork.GetRepository<Trainer>().AnyAysnc(x => x.Email == model.Email, cn);
            if (PhoneVaild || EmailVaild) return false;

            trainer.Name = model.Name;
            trainer.Email = model.Email;
            trainer.Phone = model.Phone;
            trainer.Specialty = model.Specialty;
            trainer.Address.Street = model.Street;
            trainer.Address.BuildingNumber = int.Parse(model.BuildingNumber);
            trainer.UpdatedDate = DateTime.Now;
            unitOfWork.GetRepository<Trainer>().Update(trainer);
            var result = await unitOfWork.SaveChangesAsync(cn);
            return result > 0;
        }
    }
}
