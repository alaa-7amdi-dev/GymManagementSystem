using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.BLL.Services.ViewModels.AnalyticViewModels;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Classes
{
    public class AnalyticService : IAnalyticService
    {
        private readonly IUnitOfWork unitOfWork;

        public AnalyticService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        public async Task<AnalytikcViewMode> GetDataAsync(CancellationToken cn)
        {
            var now = DateTime.UtcNow;
            var upcommingsession =await unitOfWork.GetRepository<Session>().CountAsync(x=>x.StartDate >= now , cn );
            var Incommingsession =await unitOfWork.GetRepository<Session>().CountAsync(x=>x.StartDate <= now && x.EndDAte > now , cn );
            var completesession = await unitOfWork.GetRepository<Session>().CountAsync(x=>x.EndDAte < now , cn );
            var totalmember = await unitOfWork.GetRepository<Member>().CountAsync(cn:cn);
            var totaltrainer = await unitOfWork.GetRepository<Trainer>().CountAsync(cn:cn);
            var activeemember = await unitOfWork.GetRepository<MemberShip>().CountAsync(x=>x.EndDAte>now , cn);

            return new AnalytikcViewMode
            {
                UpCommingSession = upcommingsession,
                OnCommingSessipon = Incommingsession,
                CompletedSessions = completesession,
                TotalMembers = totalmember,
                TotalTrainers = totaltrainer,
                ActiveMember = activeemember


            };
        }                        
    }
}
