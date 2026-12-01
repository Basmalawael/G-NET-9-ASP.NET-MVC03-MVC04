using GymManagement.DAL.Context;
using GymManagement.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVC1.Context;

namespace MVC_4____5
{
    public static class ProgramExtention
    {
        //Extention 1 static 2 Method Static //This 
        public static async Task MigrateAndseedDataAsync(this WebApplication app)
        {
            //Create Scope 1

            using var scope = app.Services.CreateScope();

            //Gymdbcontext :

            var dbcontext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            //Logger:
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            // Check if There Is Any Pending Migration or not .. Updated 
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            var PandingMigration = await dbcontext.Database.GetPendingMigrationsAsync();

            if (PandingMigration.Any())
            {
                await dbcontext.Database.MigrateAsync(); //Apply --Update Database 
            }

            var seedFolderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");

            await GymDataSeeding.SeediAsync(dbcontext, seedFolderPath, logger);

            await IdentityDataSeeding.SeedIdentityData(roleManager , userManager,logger);

        }
    }
}
