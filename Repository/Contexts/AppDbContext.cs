using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Models.Entities;
using Models.Identity;

namespace Repository.Contexts;

public class AppDbContext(DbContextOptions<AppDbContext> context) : IdentityDbContext<AppUser, AppRole, int>(context)
{
    public DbSet<Hotel> Hotels => Set<Hotel>();
    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Guest> Guests => Set<Guest>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<ReservationRoom> ReservationRooms => Set<ReservationRoom>();
    public DbSet<RoomGuest> RoomGuests => Set<RoomGuest>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<SeasonalPrice> SeasonalPrices => Set<SeasonalPrice>();
    public DbSet<Amenity> Amenities => Set<Amenity>();
    public DbSet<HotelAmenity> HotelAmenities => Set<HotelAmenity>();
    public DbSet<RoomTypeAmenity> RoomTypeAmenities => Set<RoomTypeAmenity>();
    public DbSet<HotelImage> HotelImages => Set<HotelImage>();
    public DbSet<RoomTypeImage> RoomTypeImages => Set<RoomTypeImage>();
    public DbSet<MaintenanceRecord> MaintenanceRecords => Set<MaintenanceRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Decimal precision
        modelBuilder.Entity<RoomType>()
            .Property(r => r.BasePrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<SeasonalPrice>()
            .Property(s => s.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<SeasonalPrice>()
            .Property(s => s.WeekendPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Reservation>()
            .Property(r => r.TotalAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Reservation>()
            .Property(r => r.DiscountAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Reservation>()
            .Property(r => r.FinalAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ReservationRoom>()
            .Property(r => r.PricePerNight)
            .HasPrecision(18, 2);

        modelBuilder.Entity<ReservationRoom>()
            .Property(r => r.TotalPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Payment>()
            .Property(p => p.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<HotelAmenity>()
            .Property(h => h.Price)
            .HasPrecision(18, 2);

        modelBuilder.Entity<MaintenanceRecord>()
            .Property(m => m.Cost)
            .HasPrecision(18, 2);

        // Unique constraints
        modelBuilder.Entity<Reservation>()
            .HasIndex(r => r.ReservationNumber)
            .IsUnique();

        modelBuilder.Entity<Room>()
            .HasIndex(r => new { r.RoomTypeId, r.RoomNumber })
            .IsUnique();

        // Global query filter for soft delete
        modelBuilder.Entity<Hotel>().HasQueryFilter(h => !h.IsDeleted);
        modelBuilder.Entity<RoomType>().HasQueryFilter(r => !r.IsDeleted);
        modelBuilder.Entity<Room>().HasQueryFilter(r => !r.IsDeleted);
        modelBuilder.Entity<Guest>().HasQueryFilter(g => !g.IsDeleted);
        modelBuilder.Entity<Reservation>().HasQueryFilter(r => !r.IsDeleted);
    }
}