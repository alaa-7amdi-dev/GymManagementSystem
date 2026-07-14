using GymManagementSystem.DAL.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.DataSeeding
{
    public class IdentityDataSeeding()
    {
        public static async Task SeedingIdentityDataAsync(RoleManager<IdentityRole> roleManger, UserManager<ApplicationUsers> userManger, ILogger logger)
        {
            try
            {
                var hasRole = await roleManger.Roles.AnyAsync();
                var hasUser = await userManger.Users.AnyAsync();

                if (hasRole && hasUser) return;

                var role = new List<IdentityRole>()
            {
                new IdentityRole("SuperAdmin"),
                new IdentityRole("Admin")

            };
                foreach (var item in role)
                {
                    if (!await roleManger.RoleExistsAsync(item.Name))
                    {
                        var result = await roleManger.CreateAsync(item);
                        if (!result.Succeeded)
                        {
                            logger.LogError($"Failed to create Role {item.Name} : {string.Join(",", result.Errors.Select(x => x.Description))}");
                        }
                    }
                }

                if (!hasUser)
                {
                    var MainUser = new ApplicationUsers()
                    {

                        FirstName = "Alaa",
                        SecoundName = "Hamdy",
                        Email = "alaa@gmail.com",
                        UserName = "alaahamdy",
                        PhoneNumber = "01203876825"

                    };
                    await userManger.CreateAsync(MainUser, "P@ss0rd");
                    await userManger.AddToRoleAsync(MainUser, "SuperAdmin");

                    var User = new ApplicationUsers()
                    {

                        FirstName = "Ahmed",
                        SecoundName = "Hamdy",
                        Email = "ahmed@gmail.com",
                        UserName = "ahmedhamdy",
                        PhoneNumber = "01203876835"

                    };
                    await userManger.CreateAsync(User, "P@ss0rd");
                    await userManger.AddToRoleAsync(User, "Admin");


                }
                logger.LogInformation("Seeding Identity Data Completed Successfully");
                return;
            }
            catch (Exception ex)
            {
                logger.LogError(ex , "Failed to seeding data");

                return;
            }
           
        }
    }
}
