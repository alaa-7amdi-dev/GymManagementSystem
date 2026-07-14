using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.Services.ViewModels.PlanViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Repository.Interfaces;
using GymManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWork unitOfWork;

        public PlanService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken cn = default)
        {
           var member = await unitOfWork.GetRepository<Plan>().GetAllAsync(cn: cn);
            return member.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });
        }

        public async Task<PlanViewModel> GetPlanByIdAsync(int id, CancellationToken cn = default)
        {
            var plan = await unitOfWork.GetRepository<Plan>().GetByIdAsync(id, cn);
            if (plan is null)
                return null;
            return new PlanViewModel
            {
                
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
                IsActive = plan.IsActive

            };

        }

        public async Task<UpdatePlanViewModel> GetPlanToUpdateaysnc(int id, CancellationToken cn = default)
        {
            var plan = await unitOfWork.GetRepository<Plan>().GetByIdAsync(id, cn);
            if (plan is null || !plan.IsActive)
                return null;
            if(await HaveActiverMemberShipAysnc(id,cn)) return null;
            else return new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

        }

        public async Task<bool> ToggeleActivationAysnc(int id, CancellationToken cn = default)
        {
            var plan = await unitOfWork.GetRepository<Plan>().GetByIdAsync(id, cn);
            if (plan == null) return false;
            if(plan.IsActive && await HaveActiverMemberShipAysnc(id,cn)) return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedDate = DateTime.UtcNow;
            unitOfWork.GetRepository<Plan>().Update(plan);
            var result = await unitOfWork.SaveChangesAsync(cn);
            return result > 0;

        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken cn = default)
        {
            var plan = await unitOfWork.GetRepository<Plan>().GetByIdAsync(id, cn);
            if (plan is null) return false;
            if(await HaveActiverMemberShipAysnc(id,cn)) return false;

            plan.Description= model.Description;
            plan.DurationDays= model.DurationDays;
            plan.Price= model.Price;
            plan.UpdatedDate=DateTime.UtcNow;

            unitOfWork.GetRepository<Plan>().Update(plan);
            var result = await unitOfWork.SaveChangesAsync(cn);
            return result > 0;

        }



        #region HelperMethod
        public async Task<bool> HaveActiverMemberShipAysnc(int planId, CancellationToken cn = default) 
        { 
         return await unitOfWork.GetRepository<MemberShip>().AnyAysnc(p=>p.PlanId==planId && p.EndDAte > DateTime.UtcNow,cn);
        }
        #endregion

    }
}
