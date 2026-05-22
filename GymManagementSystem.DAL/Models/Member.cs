using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Models
{
    public class Member : GymUser
    {
        // JoinDate = CreatedDate Of BaseEntity
        public string? Photo { get; set; }
    }
}
