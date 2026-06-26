using Hotel.Models;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace Hotel.Data
{
   
        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
            {
            }

            public DbSet<Department> Departments { get; set; }
            public DbSet<Guest> Guests { get; set; }
            public DbSet<Staff> Staffs { get; set; }
            public DbSet<Room> Rooms { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            }



        
    }
}
