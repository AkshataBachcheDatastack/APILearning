using Microsoft.EntityFrameworkCore;
using RoyalVilla_API.Models;
namespace RoyalVilla_API.Data
{
    public class ApplicationDbContext(DbContextOptions options):DbContext(options)
    {
        public DbSet<Villa> Villas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Villa>().HasData(
                new Villa
                {
                    Id = 1,
                    Name = "Royal Villa",
                    Details="Premium quality Villa",
                    Sqft=1500,
                    Rate=2500,
                    ImageUrl="",
                    Occupancy=10,
                    CreatedDate = new DateTime(2023, 5, 11, 0, 0, 0, DateTimeKind.Utc),
                    UdatedDate = new DateTime(2025, 11, 12, 0, 0, 0, DateTimeKind.Utc)
                }
                );
        }
    }
}
