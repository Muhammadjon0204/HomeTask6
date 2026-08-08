using System.Reflection;
using CoworkingBooking.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoworkingBooking.Infrastructure.Persistence;

public class CoworkingBookingDbContext : DbContext
{
    public CoworkingBookingDbContext(DbContextOptions<CoworkingBookingDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Amenity> Amenities => Set<Amenity>();
    public DbSet<RoomAmenity> RoomAmenities => Set<RoomAmenity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
