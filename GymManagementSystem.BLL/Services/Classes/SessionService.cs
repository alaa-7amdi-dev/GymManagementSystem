using AutoMapper;
using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.Services.ViewModels.SessionViewModels;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Models.Enum;
using GymManagementSystem.DAL.Repository.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ISessionRepository sessionrepository;
        private readonly IMapper mpper;

        public SessionService(IUnitOfWork unitOfWork,ISessionRepository sessionrepository,IMapper mpper)
        {
            this.unitOfWork = unitOfWork;
            this.sessionrepository = sessionrepository;
            this.mpper = mpper;
        }

        public async Task<IEnumerable<CategoryDropDowenViewModel>> categoryDropDowenAsync(CancellationToken cn = default)
        {
            var result = await unitOfWork.GetRepository<Category>().GetAllAsync(false,cn);
            return  mpper.Map<IEnumerable<CategoryDropDowenViewModel>>(result);
        }

        public async Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken cn = default)
        {
            if (model.StartDate >= model.EndDate) return Result.ValidationError("Start Date must be After EndDate");
            if (model.StartDate <= DateTime.UtcNow) return Result.ValidationError("StartDate Must be in future");

            var trainer = await unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId, cn);
            var category = await unitOfWork.GetRepository<Category>().GetByIdAsync(model.CategoryId, cn);

            if (trainer == null || category == null) return Result.NotFound(" Trainer or Category Not found");

            var isvalid = Enum.TryParse<Specialty>(category.CategoryName, false, out var categoryspecialty);
            if (!isvalid || trainer.Specialty != categoryspecialty) return Result.Faild("Faild To Create Session");

            var session = mpper.Map<CreateSessionViewModel, Session>(model);
            unitOfWork.GetRepository<Session>().Add(session);
            var result = await unitOfWork.SaveChangesAsync(cn);
            return result > 0 ? Result.Ok() : Result.Faild("faild to create session");
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionAysnc(CancellationToken cn = default)
        {
            var session = await sessionrepository.GetSessionWithTrainerAndCategoryAysnc(cn);
            if (session == null || !session.Any()) return null;

            var sessionmodels = session.Select(x => new SessionViewModel
            {
                Id = x.Id,
                Description = x.Description,
                TrainerName = x.Trainer.Name,
                CategoryName = x.Category.CategoryName,
                StartDate = x.StartDate,
                EndDate = x.EndDAte,
                Capacity = (int)x.Capacity
            }).ToList();

            foreach (var item in sessionmodels)
            {
                item.AvailableSlots = item.Capacity - await sessionrepository.GetBookedSlotsAysnc(item.Id, cn);
            }

            return sessionmodels;
        }

        public async Task<Result<SessionViewModel>> GetSessionByIDAsync(int sessionId, CancellationToken cn = default)
        {
           var session = await unitOfWork.SessionRepository.GetSpecificSessionWithTraAndCate(sessionId, cn);
            if (session is null) return Result<SessionViewModel>.NotFound("Session Not Found");
            else
            { 
              var mappped = mpper.Map<SessionViewModel>(session);
                mappped.AvailableSlots = mappped.Capacity - await unitOfWork.SessionRepository.GetBookedSlotsAysnc(sessionId, cn);
                return Result<SessionViewModel>.Ok(mappped);
            }
        }
        public async Task<IEnumerable<TrainerDropDownViewModel>> trainerDropDowenAsync(CancellationToken cn = default)
        {
            var result = await unitOfWork.GetRepository<Trainer>().GetAllAsync(false, cn);
            return mpper.Map<IEnumerable<TrainerDropDownViewModel>>(result);
        }

        public async Task<Result<UpdateSessionViewModel>> GetSessionToUpdateAsync(int sessionId, CancellationToken cn = default)
        {
            var session= await unitOfWork.GetRepository<Session>().GetByIdAsync(sessionId, cn);
            if(session is null) return Result<UpdateSessionViewModel>.NotFound("Session Not Found");
            if (session.StartDate <= DateTime.Now) return Result<UpdateSessionViewModel>.Faild("You Can't Update Session After Start Date");
            var sessionbook = await unitOfWork.SessionRepository.GetBookedSlotsAysnc(sessionId, cn);
            if(sessionbook > 0) return Result<UpdateSessionViewModel>.Faild("You Can't Update Session After Booking");
            var mapped = mpper.Map<UpdateSessionViewModel>(session);
            return Result<UpdateSessionViewModel>.Ok(mapped);
        }


        public async Task<Result> UpdateSessionAsync(int sessionId, UpdateSessionViewModel model, CancellationToken cn = default)
        {
            var result = await unitOfWork.SessionRepository.GetByIdAsync(sessionId,cn);
            if (result == null) return Result.NotFound("Session Not Found");
            if (result.StartDate <= DateTime.Now) return Result.Faild(" Can not Update This Session , So Already Start");
            if(model.StartDate >= model.EndDate) return Result.ValidationError("Start Date must be After EndDate");
            var sessionbook = await unitOfWork.SessionRepository.GetBookedSlotsAysnc(sessionId, cn);
            if (sessionbook > 0) return Result.Faild("You Can't Update Session After Booking");
            var trainer = await unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId, cn);
            var category = await unitOfWork.GetRepository<Category>().GetByIdAsync(result.CategoryId, cn);

            if (trainer == null || category == null) return Result.NotFound(" Trainer or Category Not found");

            var isvalid = Enum.TryParse<Specialty>(category.CategoryName, false, out var categoryspecialty);
            if (!isvalid || trainer.Specialty != categoryspecialty) return Result.Faild("Faild To Create Session");

           mpper.Map(model, result);
            unitOfWork.GetRepository<Session>().Update(result);
            var save = await unitOfWork.SaveChangesAsync(cn);
            return save > 0 ? Result.Ok() : Result.Faild("Faild To Update Session");



        }

        public async Task<Result> DeleteSessionAsync(int sessionId, CancellationToken cn = default)
        {
            var result = await unitOfWork.SessionRepository.GetByIdAsync(sessionId, cn);
            if (result == null) return Result.NotFound("Session Not Found");
            if(result.EndDAte >= DateTime.Now) return Result.Faild("You Can't Delete Session That not Ended yet");

            var sessionbook = await unitOfWork.SessionRepository.GetBookedSlotsAysnc(sessionId, cn);
            if(sessionbook > 0) return Result.Faild("You Can't Delete Session After Booking");

            unitOfWork.SessionRepository.Delete(result);
            var save = await unitOfWork.SaveChangesAsync(cn);
            return save > 0 ? Result.Ok() : Result.Faild("Faild To Delete Session");
        }
    }
}
