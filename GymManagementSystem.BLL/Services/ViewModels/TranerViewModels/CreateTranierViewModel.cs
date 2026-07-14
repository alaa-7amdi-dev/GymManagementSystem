using GymManagementSystem.DAL.Models.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.ViewModels.TranerViewModels
{
    public class CreateTranierViewModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public int BuildingNumber { get; set; }
        public string Phone { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public Gender Gender { get; set; }
        public Specialty Specialty { get; set; }
    }
}
