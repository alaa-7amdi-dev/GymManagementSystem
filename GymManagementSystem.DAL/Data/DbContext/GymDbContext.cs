using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;


namespace GymManagementSystem.DAL.Data.DbContext
{
    public class GymDbContext : IdentityDbContext<ApplicationUsers>

    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options) 
        {
            
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=\\\\.\\pipe\\MSSQL$SQLEXPRESS\\sql\\query;Database=GymSystem;Trusted_Connection=True;TrustServerCertificate=True;");

        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            modelBuilder.Entity<ApplicationUsers>(p => 
            { 
                p.Property(e => e.FirstName).HasColumnType("varchar").HasMaxLength(50).IsRequired();
                p.Property(e => e.SecoundName).HasColumnType("varchar").HasMaxLength(50).IsRequired();


            });
        }
         public DbSet<Plan> Plans { get; set; }
         public DbSet<Session> Sessions { get; set; }
         public DbSet<Member> Members { get; set; }
         public DbSet<Booking> Bookings { get; set; }
         public DbSet<Category> Categories { get; set; }
         public DbSet<Trainer> Trainers { get; set; }
         public DbSet<MemberShip> MemberShips { get; set; }
         public DbSet<HealthRecord> HealthRecords { get; set; }





    }
}
