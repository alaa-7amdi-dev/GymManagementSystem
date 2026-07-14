using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.DAL.Data.DbContext;
using System.Reflection;

namespace GymManagementSystem.DAL.Repository.Classes
{
    public class SessionRepository : GenericRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext context;

        public SessionRepository(GymDbContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<int> GetBookedSlotsAysnc(int sessionId, CancellationToken cn = default)
        {
          return await context.Bookings.AsNoTracking().CountAsync(b => b.SessionId == sessionId, cn);
        }

        public async Task<IEnumerable<Session>> GetSessionWithTrainerAndCategoryAysnc(CancellationToken cn = default)
        {

            var session = context.Sessions.AsNoTracking().Include(t => t.Trainer).Include(c=>c.Category);
            return await session.ToListAsync(cn);
        }

        public async Task<Session?> GetSpecificSessionWithTraAndCate(int sessionId, CancellationToken cn = default)
        {
           return await context.Sessions.AsNoTracking().Include(x=>x.Trainer).Include(c=>c.Category).FirstOrDefaultAsync(x=>x.Id==sessionId);
        }
    }
}
