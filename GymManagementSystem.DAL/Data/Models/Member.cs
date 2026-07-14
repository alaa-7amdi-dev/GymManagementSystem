using GymManagementSystem.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Models
{
    public class Member : GymUser
    {
        // JoinDate = CreatedDate Of BaseEntity
        public string? Photo { get; set; }

        public HealthRecord HealthRecord { get; set; } = default!;

        public ICollection<MemberShip> MemberShips { get; set; } = default!;

        public ICollection<Booking> MemberSession { get; set; } = default!;
    }
}
