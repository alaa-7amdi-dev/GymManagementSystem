using GymManagementSystem.BLL.Common;
using GymManagementSystem.BLL.Services.ViewModels.SessionViewModels;
using GymManagementSystem.BLL.Services.ViewModels.TranerViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionAysnc(CancellationToken cn=default); 
        Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken cn=default);
        Task<IEnumerable<TrainerDropDownViewModel>> trainerDropDowenAsync(CancellationToken cn=default);
        Task<IEnumerable<CategoryDropDowenViewModel>> categoryDropDowenAsync(CancellationToken cn=default);
        Task<Result<SessionViewModel>> GetSessionByIDAsync(int sessionId, CancellationToken cn=default);
        Task<Result<UpdateSessionViewModel>> GetSessionToUpdateAsync(int sessionId, CancellationToken cn=default);
        Task<Result> UpdateSessionAsync(int sessionId, UpdateSessionViewModel model, CancellationToken cn=default);
        Task<Result> DeleteSessionAsync(int sessionId, CancellationToken cn=default);
    }
}
