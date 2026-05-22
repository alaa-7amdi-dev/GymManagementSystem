using GymManagementSystem.DAL.Models.Enum;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Models
{
    public class GymUser : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public DateOnly DateOfBirth { get; set; }
        public Address? Address { get; set; }
        public Gender Gender { get; set; }
    }

    public class Address
    {
        public int BuildingNumber { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }

    }
}
