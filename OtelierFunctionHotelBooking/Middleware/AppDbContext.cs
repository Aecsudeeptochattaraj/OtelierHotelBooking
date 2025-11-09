using Microsoft.EntityFrameworkCore;
using OtelierFunctionHotelBooking.Models;

namespace OtelierFunctionHotelBooking.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Hotel> hotels { get; set; } = null!;
        public DbSet<Bookings> Bookings { get; set; } = null!;
        public DbSet<userroles> userroles { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Bookings>(entity =>
            {
                entity.ToTable("bookings");
                entity.HasKey(b => b.BookingId);
                entity.Property(b => b.BookingId).HasColumnName("id");
                entity.Property(b => b.HotelId).HasColumnName("hotelid");
                entity.Property(b => b.GuestName).HasColumnName("customername");
                entity.Property(b => b.CheckInDate).HasColumnName("checkindate");
                entity.Property(b => b.CheckOutDate).HasColumnName("checkoutdate");
                entity.Property(b => b.CreatedBy).HasColumnName("createdby");
            });
            modelBuilder.Entity<userroles>().ToTable("userroles");
            modelBuilder.Entity<Hotel>().ToTable("hotels");
        }
    }
}
