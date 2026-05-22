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
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(p => p.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(p => p.Email).HasColumnType("varchar").HasMaxLength(100);
            builder.HasIndex(p=>p.Email);
            builder.HasIndex(p=>p.Phone);
            builder.ToTable(ta => 
            {
                ta.HasCheckConstraint("EmailCheck","Email like '_%@_%._%'");
                ta.HasCheckConstraint("PhoneCheck", "(Phone like '010%' or Phone like '011%' or Phone like '012%' or Phone like '015%') AND len(Phone) = 11");
            });
            builder.OwnsOne(add => add.Address, add => 
            {
                add.Property(p => p.Street).
                HasColumnType("varchar").
                HasMaxLength(30)
                .HasColumnName("Street");
                add.Property(p => p.City).
                HasColumnType("varchar")
                .HasMaxLength(30)
                .HasColumnName("City");
 
            });
        }
    }
}
