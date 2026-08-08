using CoworkingBooking.Application.Interfaces.Repositories;
using CoworkingBooking.Domain.Entities;
using CoworkingBooking.Domain.Enums;
using CoworkingBooking.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CoworkingBooking.Infrastructure.Repositories;

public class BookingRepository : RepositoryBase<Booking>, IBookingRepository
{
    public BookingRepository(CoworkingBookingDbContext context) : base(context)
    {
    }

    public async Task<Booking?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(b => b.User)
            .Include(b => b.Room)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Booking>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(b => b.User)
            .Include(b => b.Room)
            .AsNoTracking()
            .OrderByDescending(b => b.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Booking>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(b => b.User)
            .Include(b => b.Room)
            .AsNoTracking()
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.StartTime)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Booking>> GetByRoomAndDateRangeAsync(
        int roomId, DateTime start, DateTime end, int? excludeBookingId = null, CancellationToken cancellationToken = default)
    {
        var query = DbSet.Where(b =>
            b.RoomId == roomId &&
            (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed) &&
            b.StartTime < end && b.EndTime > start);

        if (excludeBookingId.HasValue)
        {
            query = query.Where(b => b.Id != excludeBookingId.Value);
        }

        return await query.AsNoTracking().ToListAsync(cancellationToken);
    }
}
