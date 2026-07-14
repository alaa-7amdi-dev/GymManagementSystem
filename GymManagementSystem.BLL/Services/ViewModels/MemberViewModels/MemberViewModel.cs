using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.ViewModels.MemberViewModels
{
    public class MemberViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string? Photo { get; set; }
        public string Gender { get; set; }
        //Details data
        public string? Address { get; set; }
        public string? PlanName { get; set; }
        public string? DateOfBirth { get; set; }
        public string? MemeberShipStartDate { get; set; }
        public string? MemeberShipEndDate { get; set; }




    }
}
