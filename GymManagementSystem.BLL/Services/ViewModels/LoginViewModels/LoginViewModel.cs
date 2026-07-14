using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.ViewModels.LoginViewModels
{
    public class LoginViewModel
    {
        public string Email { get; set; } = default!;
        public string PassWord { get; set; } = default!;
        public bool RmemberMe { get; set; } 

    }
}
