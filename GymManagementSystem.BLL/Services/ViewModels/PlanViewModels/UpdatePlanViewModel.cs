using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.ViewModels.PlanViewModels
{
    public class UpdatePlanViewModel
    {
        public string PlanName { get; set; }
        public string Description { get; set; }
        public  int DurationDays { get; set; }
        public decimal Price { get; set; }
    }
}
