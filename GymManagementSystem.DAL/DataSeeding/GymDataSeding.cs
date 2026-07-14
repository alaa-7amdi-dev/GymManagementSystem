using GymManagementSystem.DAL.Data.DbContext;
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GymManagementSystem.DAL.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext context , string FolderNamePath , ILogger logger , CancellationToken cn = default) 
        {
            try
            {
                if (!await context.Plans.AnyAsync())
                { 
                  
                    var plans = LoadJsonData<Plan>(FolderNamePath, "Plans.json");
                    if (plans.Any())
                    {
                        context.Plans.AddRange(plans);
                       
                        logger.LogInformation($"Plans Seeded With count {plans.Count}");

                    }

                    if (context.ChangeTracker.HasChanges())
                    {
                        await context.SaveChangesAsync(cn);

                    }
                    else
                        logger.LogInformation("Plans Already seeding");

                }

            }
            catch (Exception en)
            {
                logger.LogError(en,"Error occurred while seeding GymData.");
                throw;
            }
        
        }

        private static List<T> LoadJsonData<T>(string folderpath, string Filepath)
        {
            var filePath = Path.Combine(folderpath, Filepath);
            if (!File.Exists(filePath)) throw new Exception($"File not found: {filePath}");

            var data = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];



        }



    }


}
