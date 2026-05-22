using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Models
{
    public class Session : BaseEntity
    {
        public string Description { get; set; } = default!;
        public decimal Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDAte { get; set; }

    }
}
