using CoworkingBooking.Application.Interfaces.Repositories;
using CoworkingBooking.Domain.Entities;
using CoworkingBooking.Domain.Enums;
using CoworkingBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CoworkingBooking.Infrastructure.Repositories;

public class RoomRepository : RepositoryBase<Room>, IRoomRepository
{
    public RoomRepository(CoworkingBookingDbContext context) : base(context)
    {
    }

    public async Task<Room?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        // Tracked on purpose: RoomService reuses this to mutate RoomAmenities during Update.
        return await DbSet
            .Include(r => r.Location)
            .Include(r => r.RoomAmenities)
                .ThenInclude(ra => ra.Amenity)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Room>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(r => r.Location)
            .Include(r => r.RoomAmenities)
                .ThenInclude(ra => ra.Amenity)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Room>> GetAvailableRoomsAsync(
        DateTime start, DateTime end, int? capacity, int? locationId, CancellationToken cancellationToken = default)
    {
        var query = DbSet
            .Include(r => r.Location)
            .Include(r => r.RoomAmenities)
                .ThenInclude(ra => ra.Amenity)
            .Where(r => !r.Bookings.Any(b =>
                (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed) &&
                b.StartTime < end && b.EndTime > start));

        if (capacity.HasValue)
        {
            query = query.Where(r => r.Capacity >= capacity.Value);
        }

        if (locationId.HasValue)
        {
            query = query.Where(r => r.LocationId == locationId.Value);
        }

        return await query.AsNoTracking().ToListAsync(cancellationToken);
    }
}
