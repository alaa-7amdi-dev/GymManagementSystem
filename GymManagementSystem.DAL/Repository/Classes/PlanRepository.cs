using GymManagementSystem.DAL.Data.DbContext;
using GymManagementSystem.DAL.Repository.Interfaces;
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repository.Classes
{
    public class PlanRepository : GenericRepository<Plan>, IPlanRepository
    {
        public PlanRepository(GymDbContext context) : base(context)
        {
        }
        
        public Task<IEnumerable<Plan>> GetPlanWithMemeber()
        {
            throw new NotImplementedException();
        }
    }
}
