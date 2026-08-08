using CoworkingBooking.Domain.Entities;

namespace CoworkingBooking.Application.Interfaces.Repositories;

public interface IRoomRepository : IRepository<Room>
{
    /// <summary>Returns a room with Location, RoomAmenities and Amenities eagerly loaded.</summary>
    Task<Room?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Room>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns rooms that have no overlapping active booking within [start, end) and match the optional filters.</summary>
    Task<IReadOnlyList<Room>> GetAvailableRoomsAsync(
        DateTime start,
        DateTime end,
        int? capacity,
        int? locationId,
        CancellationToken cancellationToken = default);
}
