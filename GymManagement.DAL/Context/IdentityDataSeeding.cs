using GymManagement.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Context
{
    public class IdentityDataSeeding
    {
        //Seedinr One Onlyy 
        public static async Task SeedIdentityData(RoleManager<IdentityRole> roleManager,
                                            UserManager<ApplicationUser> userManager,
                                            ILogger logger,
                                            CancellationToken ct = default)
        {


            try
            {
                //Check If User Or Role Exists Or Not 
                bool HasUser = await userManager.Users.AnyAsync(ct);
                bool HasRole = await roleManager.Roles.AnyAsync(ct);

                if (HasRole && HasUser) return; // اخرج متكملش 

                var roles = new List<IdentityRole>()
            {
                new IdentityRole("SuperAdmin"),
                new IdentityRole("Admin")
            };

                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role.Name))
                    {
                        var roleResult = await roleManager.CreateAsync(role);

                        if (!roleResult.Succeeded)
                        {
                            logger.LogError($"Failed To Add Role  {role.Name}");
                        }
                    }
                }

                if (!HasUser)
                {
                    var MainAdmin = new ApplicationUser()
                    {
                        FirstName = "Basmala",
                        LastName = "Wael",
                        Email = "basmala@gmail.com",
                        UserName = "BasmalaWael",
                        PhoneNumber = "01152334043"
                    };

                    await userManager.CreateAsync(MainAdmin, "P@ssw0rd");
                    await userManager.AddToRoleAsync(MainAdmin, "SuperAdmin");

                    var Admin = new ApplicationUser()
                    {
                        FirstName = "Lalian",
                        LastName = "Mohamed",
                        Email = "lalian@gmail.com",
                        UserName = "lalianMohamed",
                        PhoneNumber = "01152334044"
                    };

                    await userManager.CreateAsync(Admin, "P@ssw0rd");
                    await userManager.AddToRoleAsync(Admin, "Admin");


                    logger.LogInformation("Identity Seeded Successfully");

                }

            }



            catch(Exception ex)
            {
                logger.LogError(ex.Message);
                return;
            }

        }
    }
}
