using GymManagementSystem.DAL.Repository.Interfaces;
using GymManagementSystem.DbContext;
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repository.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _context;
        public PlanRepository(GymDbContext dbContext)
        {
            _context = dbContext;
        }
        public Task<int> AddPlanAsync(Plan plan, CancellationToken cn = default)
        {
            _context.Plans.Add(plan);
            return _context.SaveChangesAsync(cn);
        }

        public Task<int> DeletePlanAsync(Plan plan, CancellationToken cn = default)
        {
            _context.Plans.Remove(plan);
            return _context.SaveChangesAsync(cn);
        }

        public async Task<IEnumerable<Plan>> GetAllPlanAsync(bool tracking = false, CancellationToken cn = default)
        {
            IQueryable<Plan> query = tracking? _context.Plans : _context.Plans.AsNoTracking();
            return await query.ToListAsync(cn);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken cn = default)
        {
            return await _context.Plans.FindAsync(id);
        }

        public Task<int> UpdatePlanAsync(Plan plan, CancellationToken cn = default)
        {
           _context.Plans.Update(plan);
            return _context.SaveChangesAsync(cn);
        }
    }
}
