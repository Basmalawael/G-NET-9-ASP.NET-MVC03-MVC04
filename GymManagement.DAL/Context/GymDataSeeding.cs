using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MVC1.Context;
using MVC1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GymManagement.DAL.Context
{
    public static class GymDataSeeding
    {
        //Static => Helper , Utility Classes: 
        public static async Task SeediAsync(GymDbContext dbContext , string SeedFolderPath ,ILogger logger)
        {
            try
            {
                //Get data From json File 
                //Check If Table Has Plan Data Or Not 
                if (!await dbContext.Plans.AnyAsync())
                {
                    //Seed From json File
                    var plans = LoadDataFromjsonFile<Plan>(SeedFolderPath, "plans.json");

                    if (plans.Any())
                    {
                        dbContext.AddRange(plans);
                        logger.LogInformation($"Plans Seeded With Count ={plans.Count}");
                    }
                    //Save Changes 

                    //يأخذ القائمة التي قرأها ويجهزها للإضافة في قاعدة البيانات (تصبح حالتها في الـ Change Tracker هي Added
                    //
                    if (dbContext.ChangeTracker.HasChanges())

                        await dbContext.SaveChangesAsync();

                    else
                        logger.LogInformation("Plan Already Seeded");

                }
            }
            catch(Exception ex)
            {
                logger.LogInformation( ex ,"Seeging Failed");
                throw;
            }

          

        }




        public static List<T> LoadDataFromjsonFile<T>(string folderPath , string fileName)
        {
            //D:\ROUTE\MVC 4 && 5\MVC 4 && 5\wwwroot\          Files\plan.json

            var filePath = Path.Combine(folderPath , fileName);

            if (!File.Exists(filePath))
                throw new FileNotFoundException("File Data Not Found! ");

            //Read 
            var data = File.ReadAllText(filePath);

            //Ignor Capital and Small

            var option = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<List<T>>(data, option) ?? [] ;
        }

    }
}
