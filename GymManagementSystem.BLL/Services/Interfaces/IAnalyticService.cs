using GymManagementSystem.BLL.Services.ViewModels.AnalyticViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Interfaces
{
    public interface IAnalyticService
    {
        Task<AnalytikcViewMode> GetDataAsync(CancellationToken cn);
    }
}
