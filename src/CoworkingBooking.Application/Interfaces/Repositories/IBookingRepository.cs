using CoworkingBooking.Domain.Entities;

namespace CoworkingBooking.Application.Interfaces.Repositories;

public interface IBookingRepository : IRepository<Booking>
{
    /// <summary>Returns a booking with User and Room eagerly loaded.</summary>
    Task<Booking?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Booking>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Booking>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns active (Pending/Confirmed) bookings for the room that overlap the [start, end) time range.
    /// Used to detect double-booking before creating or updating a reservation.
    /// </summary>
    Task<IReadOnlyList<Booking>> GetByRoomAndDateRangeAsync(
        int roomId,
        DateTime start,
        DateTime end,
        int? excludeBookingId = null,
        CancellationToken cancellationToken = default);
}
