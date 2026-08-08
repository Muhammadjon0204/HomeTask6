using CoworkingBooking.Application.Common;
using CoworkingBooking.Application.DTOs;
using CoworkingBooking.Application.Interfaces.Repositories;
using CoworkingBooking.Application.Interfaces.Services;
using CoworkingBooking.Domain.Entities;
using CoworkingBooking.Domain.Enums;

namespace CoworkingBooking.Application.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IUserRepository _userRepository;
    private readonly IRoomRepository _roomRepository;

    public BookingService(
        IBookingRepository bookingRepository,
        IUserRepository userRepository,
        IRoomRepository roomRepository)
    {
        _bookingRepository = bookingRepository;
        _userRepository = userRepository;
        _roomRepository = roomRepository;
    }

    public async Task<Result<BookingDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var booking = await _bookingRepository.GetByIdWithDetailsAsync(id, cancellationToken);
        return booking is null
            ? Result.Failure<BookingDto>(Errors.Booking.NotFound(id))
            : Result.Success(ToDto(booking));
    }

    public async Task<Result<IReadOnlyList<BookingDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var bookings = await _bookingRepository.GetAllWithDetailsAsync(cancellationToken);
        return Result.Success<IReadOnlyList<BookingDto>>(bookings.Select(ToDto).ToList());
    }

    public async Task<Result<IReadOnlyList<BookingDto>>> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return Result.Failure<IReadOnlyList<BookingDto>>(Errors.User.NotFound(userId));
        }

        var bookings = await _bookingRepository.GetByUserIdAsync(userId, cancellationToken);
        return Result.Success<IReadOnlyList<BookingDto>>(bookings.Select(ToDto).ToList());
    }

    public async Task<Result<BookingDto>> CreateAsync(CreateBookingDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.EndTime <= dto.StartTime)
        {
            return Result.Failure<BookingDto>(Errors.Booking.InvalidPeriod);
        }

        var user = await _userRepository.GetByIdAsync(dto.UserId, cancellationToken);
        if (user is null)
        {
            return Result.Failure<BookingDto>(Errors.User.NotFound(dto.UserId));
        }

        var room = await _roomRepository.GetByIdAsync(dto.RoomId, cancellationToken);
        if (room is null)
        {
            return Result.Failure<BookingDto>(Errors.Room.NotFound(dto.RoomId));
        }

        var overlapping = await _bookingRepository.GetByRoomAndDateRangeAsync(
            dto.RoomId, dto.StartTime, dto.EndTime, excludeBookingId: null, cancellationToken);

        if (overlapping.Count > 0)
        {
            return Result.Failure<BookingDto>(Errors.Booking.RoomAlreadyBooked);
        }

        var booking = Booking.Create(dto.UserId, dto.RoomId, dto.StartTime, dto.EndTime);
        await _bookingRepository.AddAsync(booking, cancellationToken);

        var created = await _bookingRepository.GetByIdWithDetailsAsync(booking.Id, cancellationToken);
        return Result.Success(ToDto(created!));
    }

    public async Task<Result> CancelAsync(int id, CancellationToken cancellationToken = default)
    {
        var booking = await _bookingRepository.GetByIdAsync(id, cancellationToken);
        if (booking is null)
        {
            return Result.Failure(Errors.Booking.NotFound(id));
        }

        if (!booking.CanBeCancelled())
        {
            return Result.Failure(Errors.Booking.CannotCancel);
        }

        booking.Status = BookingStatus.Cancelled;
        await _bookingRepository.UpdateAsync(booking, cancellationToken);
        return Result.Success();
    }

    private static BookingDto ToDto(Booking booking) => new(
        booking.Id,
        booking.UserId,
        booking.User?.FullName ?? string.Empty,
        booking.RoomId,
        booking.Room?.Name ?? string.Empty,
        booking.StartTime,
        booking.EndTime,
        booking.Status,
        booking.CreatedAt);
}
