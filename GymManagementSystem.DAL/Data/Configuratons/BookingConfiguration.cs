using GymManagementSystem.DAL.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.Data.Configuratons
{
    internal class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
;            builder.Ignore(p =>p.Id);
            builder.HasKey(p=> new {p.MemberId,p.SessionId });

            builder.Property(p=>p.CreatedDate).HasDefaultValueSql("GETDATE()").HasColumnName("BookingDate");

        }
    }
}
