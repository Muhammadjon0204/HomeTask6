using CoworkingBooking.Domain.Entities;
using CoworkingBooking.Infrastructure.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoworkingBooking.Infrastructure.Persistence.Configurations;

public class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.ToTable("Locations");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.City)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(l => l.Address)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(l => l.Description)
            .HasMaxLength(1000);

        builder.HasMany(l => l.Rooms)
            .WithOne(r => r.Location)
            .HasForeignKey(r => r.LocationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(SeedData.Locations);
    }
}
