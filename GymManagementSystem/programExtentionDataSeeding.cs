using GymManagementSystem.DAL.Data.DbContext;
using GymManagementSystem.DAL.Data.Models;
using GymManagementSystem.DAL.DataSeeding;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GymManagementSystem.PL
{
    public static class programExtentionDataSeeding
    {
        public async static Task MigrationDataSeedinvgAasync( this WebApplication app)
        {
            var scope = app.Services.CreateScope();

            var dbcontext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logeer = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var userManger = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUsers>>();
            var roleManger = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var pendingmigration = dbcontext.Database.GetPendingMigrations();
            if (pendingmigration.Any())
            {
                logeer.LogInformation($"Applying {pendingmigration.Count()} pending migrations...");
                dbcontext.Database.Migrate();

            }
            var seedingfolderpath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDataSeeding.SeedAsync(dbcontext, seedingfolderpath, logeer);
          await  IdentityDataSeeding.SeedingIdentityDataAsync(roleManger , userManger ,logeer);

        }
    }
}
