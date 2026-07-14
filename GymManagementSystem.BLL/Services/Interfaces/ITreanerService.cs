using GymManagementSystem.BLL.Services.ViewModels.TranerViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Interfaces
{
    public interface ITreanerService
    {
        Task<IEnumerable<TranerViewModel>> GetAllTreanerAysnc(CancellationToken cn=default);
        Task<TranerViewModel> GetTrainerDetailsAysnc(int trainerId , CancellationToken cn = default);
        Task<TrainerToUpdateViewModel> TrainerToUpdateViewModelAync(int trainerId, CancellationToken cn = default);
        Task<bool> UpdateTrainerAysnc(int trainerId,TrainerToUpdateViewModel model ,CancellationToken cn =default);
        Task<bool> CreateTrainerAysnc(CreateTranierViewModel model , CancellationToken cn=default);
        Task<bool> RemoveTrainerAysnc(int trainerId, CancellationToken cn=default);


    }
}
