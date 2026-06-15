using GymManagement.BLL.Service.Class;
using GymManagement.BLL.Service.Interface;
using GymManagement.DAL.Repository.Classes;
using GymManagement.DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using MVC1.Context;

namespace MVC_4____5
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddDbContext<GymDbContext>();
            builder.Services.AddControllersWithViews();

            //DI 
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>)); // because GenericRepository
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<ITrainerService , TrainerService>(); //4 
            builder.Services.AddScoped<IPlanServices, PlanServices>();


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

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
