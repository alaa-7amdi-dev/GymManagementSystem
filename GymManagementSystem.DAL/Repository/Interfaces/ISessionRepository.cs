using GymManagementSystem.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Repository.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetSessionWithTrainerAndCategoryAysnc(CancellationToken cn=default);
        Task<int> GetBookedSlotsAysnc(int sessionId, CancellationToken cn = default);
        Task<Session?> GetSpecificSessionWithTraAndCate(int sessionId,CancellationToken cn=default);  
    }
}
