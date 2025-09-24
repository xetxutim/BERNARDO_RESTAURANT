using Microsoft.EntityFrameworkCore;
using BERNARDO_PEIPT2.Models;

namespace BERNARDO_PEIPT2.Services
{
    public class RestaurantReservationDbContext : DbContext
    {
        public DbSet<RestaurantService> Restaurants { get; init; }
        public DbSet<Reservation> Reservations { get; init; }

        public RestaurantReservationDbContext(DbContextOptions options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RestaurantService>();
            modelBuilder.Entity<Reservation>();
        }
    }
}