using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SteakHouseMirac.Models;

namespace SteakHouseMirac.Contexts
{
    public class DataContext : IdentityDbContext<IdentityUser>
    {
        public DataContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Position> Positions { get; set; }

        public DbSet<Chef> Chefs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Position>().HasData(
                new Position() { Id = 1 , Name = "Kitchen Manager" },
                new Position() { Id = 2, Name = "Co-Founder" },
                new Position() { Id = 3, Name = "Senior Chef" }

            );

            modelBuilder.Entity<Chef>().HasData(
                new Chef() { Id = 1 , Name = "Sandar" , ImagePath = "chef1.jpg" , PositionId = 1},
                new Chef() { Id = 2, Name = "Candy", ImagePath = "chef2.jpg", PositionId = 2 },
                new Chef() { Id = 3, Name = "Name", ImagePath = "chef3.jpg", PositionId = 3 }

            );


            modelBuilder.ApplyConfigurationsFromAssembly(typeof(DataContext).Assembly);


            base.OnModelCreating(modelBuilder);
        }



    }
}
