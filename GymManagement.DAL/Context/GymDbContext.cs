using GymManagement.DAL.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVC1.FluentConfigration;
using MVC1.Models;
using System.Reflection;

namespace MVC1.Context
{
    public class GymDbContext : IdentityDbContext<ApplicationUser>
    { 
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
           modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());   
        }



        #region Table

        public DbSet<Plan>Plans { get; set; }
        public DbSet<Member>Members { get; set; }
        public DbSet<Category>Categories  { get; set; }
        public DbSet<HealthRecord>HealthRecords { get; set; }
        public DbSet<Session>Sessions { get; set; }
        public DbSet<Trainer>Trainers { get; set; }
        public DbSet<MemberShip>MemberShips { get; set; }
        public DbSet<Booking>Bookings { get; set; }
     

        #endregion
    }
}
