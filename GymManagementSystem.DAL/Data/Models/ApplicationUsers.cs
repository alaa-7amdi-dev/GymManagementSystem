using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Data.Models
{
    public class ApplicationUsers : IdentityUser
    {
        public string FirstName { get; set; } =default!;
        public string SecoundName { get; set; } = default!;
    }
}
