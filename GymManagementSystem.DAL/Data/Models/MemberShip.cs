using GymManagementSystem.DAL.Models;
using GymManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Data.Models
{
    public class MemberShip : BaseEntity
    {
        public Plan Plan { get; set; } = default!;
        public int PlanId { get; set; }
        public Member Member { get; set; } = default!;
        public int MemberId { get; set; }
        public DateTime EndDAte { get; set; }
        public String  Status => EndDAte > DateTime.Now ? "Active" : "Expired";
        public bool  IsActive => EndDAte > DateTime.Now;

    }
}

