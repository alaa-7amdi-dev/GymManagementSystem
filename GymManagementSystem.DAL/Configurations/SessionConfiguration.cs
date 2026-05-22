using GymManagementSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Configurations
{
    internal class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(ta => 
            {
                ta.HasCheckConstraint("CapacityCheck", "Capacity BETWEEN 1 AND 25");
                ta.HasCheckConstraint("ENDDATECheck", "EndDate > StartDate");
             });
        }
    }
}
