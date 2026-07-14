using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.ViewModels.AnalyticViewModels
{
    public class AnalytikcViewMode
    {
        public int TotalTrainers { get; set; }
        public int TotalMembers { get; set; }
        public int UpCommingSession { get; set; }
        public int ActiveMember { get; set; }
        public int OnCommingSessipon { get; set; }
        public int CompletedSessions { get; set; }
    }
}
