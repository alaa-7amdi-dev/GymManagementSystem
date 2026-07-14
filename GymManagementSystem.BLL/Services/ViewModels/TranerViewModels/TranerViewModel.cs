using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.ViewModels.TranerViewModels
{
    public class TranerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Photo { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Adress { get; set; }
        public string DateOfBirth { get; set; }
        public string Gende { get; set; }
        public string Specialties { get; set; }
    }
}
