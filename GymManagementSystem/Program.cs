using GymManagementSystem.BLL.Services.Classes;
using GymManagementSystem.BLL.Services.Interfaces;
using GymManagementSystem.DAL.Data.DbContext;
using GymManagementSystem.DAL.Repository.Classes;
using GymManagementSystem.DAL.Repository.Interfaces;
using GymManagementSystem.BLL.Services;
using Microsoft.CodeAnalysis.Options;
using Microsoft.EntityFrameworkCore;
using System.Xml.Serialization;
using Microsoft.Extensions.DependencyInjection;
using GymManagementSystem.DAL.DataSeeding;
using System.Threading.Tasks;
using GymManagementSystem.PL;
using GymManagementSystem.BLL.Services.Attachment;
using GymManagementSystem.DAL.Data.Models;
using Microsoft.AspNetCore.Identity;

namespace GymManagementSystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            //builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IAttachment , AttachmentService>();
            builder.Services.AddScoped<ITreanerService, TreanerService>();
            builder.Services.AddScoped<ISessionService , SessionService>();
            builder.Services.AddScoped<ISessionRepository ,SessionRepository>();
            builder.Services.AddScoped<IAnalyticService , AnalyticService>();
            builder.Services.AddScoped<IPlanService, PlanService>();
            //builder.Services.AddAutoMapper(m => m.AddProfile(new MappingProfile()));
            builder.Services.AddAutoMapper(x=> x.AddProfile( new MappingProfile()));
            //builder.Services.AddAutoMapper(typeof(MappingProfile));
            builder.Services.AddDbContext<GymDbContext>(Option =>
            {
                Option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnetion"));
            });

            builder.Services.AddIdentity<ApplicationUsers, IdentityRole>(config =>
            { 
                config.Password.RequiredLength = 6;
                config.Password.RequireDigit = true;
                config.Password.RequireLowercase = true;
                config.Password.RequireUppercase = true;
                config.Password.RequireLowercase = true;
                config.Password.RequireUppercase = true;
            

            }).AddEntityFrameworkStores<GymDbContext>();

            var app = builder.Build();

           await app.MigrationDataSeedinvgAasync();


            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
