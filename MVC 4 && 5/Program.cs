using AutoMapper;
using GymManagement.BLL.Profiles;
using GymManagement.BLL.Service.Class;
using GymManagement.BLL.Service.Interface;
using GymManagement.DAL.Context;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repository.Classes;
using GymManagement.DAL.Repository.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVC1.Context;
using System.Threading.Tasks;

namespace MVC_4____5
{
    public class Program
    {
        public static async Task Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);


          //  builder.Services.AddDbContext<GymDbContext>();
            builder.Services.AddControllersWithViews();

            //DI  //Ctor 
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>)); // because GenericRepository
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<UnitOfWork>(); // <-
            builder.Services.AddScoped<ITrainerService , TrainerService>(); //4 
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped<IPlanServices, PlanServices>();
            builder.Services.AddScoped<IMembershipService, MemberShipService>();

            builder.Services.AddScoped<ISessionRepository, SessionRepository>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();
            builder.Services.AddAutoMapper(X=>X.AddProfile(new MappingProfile()));
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
                            .AddEntityFrameworkStores<GymDbContext>();
            //??? ?? ?? Dbcontext 

            builder.Services.ConfigureApplicationCookie(options =>
            {
                //Default Routes :
                //  options.LoginPath = "/Account/Login";
                //  options.AccessDeniedPath = "/Account/AccessDenied";

            });



            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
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

            //Seeding:

            await app.MigrateAndseedDataAsync();

            app.Run();
        }
    }
}
