using GymManagementSystem.BLL.Services.ViewModels.PlanViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken cn = default);
        Task<PlanViewModel> GetPlanByIdAsync(int id, CancellationToken cn = default);
        Task<UpdatePlanViewModel?> GetPlanToUpdateaysnc(int id, CancellationToken cn = default);
        Task<bool> ToggeleActivationAysnc(int id, CancellationToken cn = default);
        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken cn = default);
    }
}
