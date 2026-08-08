using CoworkingBooking.Application.Common;
using CoworkingBooking.Application.DTOs;

namespace CoworkingBooking.Application.Interfaces.Services;

public interface IRoomService
{
    Task<Result<RoomDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RoomDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<RoomDto>> CreateAsync(CreateRoomDto dto, CancellationToken cancellationToken = default);

    Task<Result<RoomDto>> UpdateAsync(int id, UpdateRoomDto dto, CancellationToken cancellationToken = default);

    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<RoomDto>>> GetAvailableRoomsAsync(
        RoomAvailabilityQuery query, CancellationToken cancellationToken = default);
}
