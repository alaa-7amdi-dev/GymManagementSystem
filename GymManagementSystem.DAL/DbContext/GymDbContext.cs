using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;


namespace GymManagementSystem.DbContext
{
    public class GymDbContext : Microsoft.EntityFrameworkCore.DbContext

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
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
         public DbSet<Plan> Plans { get; set; }
    }
}
