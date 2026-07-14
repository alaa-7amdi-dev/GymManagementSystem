using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.DAL.Data.Configuratons
{
    public class PlanConfig : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnType("varchar");
            builder.Property(p => p.Description)
                .HasMaxLength(200);
            builder.Property(p => p.Price).HasPrecision(10, 2);
            builder.Property(p => p.CreatedDate)
                .HasDefaultValueSql("GETDATE()");
            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("CK_Plan_DurationDays", "DurationDays Between 1 and 365");
            }
            );
                
        }
    }
}
