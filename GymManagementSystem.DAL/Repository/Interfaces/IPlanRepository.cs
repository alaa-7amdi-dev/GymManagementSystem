using GymManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repository.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlanAsync(bool tracking = false, CancellationToken cn = default);
        Task<Plan?> GetPlanByIdAsync(int id , CancellationToken cn = default);
        Task<int> AddPlanAsync(Plan plan, CancellationToken cn = default);
        Task<int> UpdatePlanAsync(Plan plan, CancellationToken cn = default);
        Task<int> DeletePlanAsync(Plan plan, CancellationToken cn = default);
    }
}
