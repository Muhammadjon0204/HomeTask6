using CoworkingBooking.Application.Common;
using CoworkingBooking.Application.DTOs;

namespace CoworkingBooking.Application.Interfaces.Services;

public interface IBookingService
{
    Task<Result<BookingDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<BookingDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<BookingDto>>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);

    Task<Result<BookingDto>> CreateAsync(CreateBookingDto dto, CancellationToken cancellationToken = default);

    Task<Result> CancelAsync(int id, CancellationToken cancellationToken = default);
}
