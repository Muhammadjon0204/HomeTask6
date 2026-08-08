using CoworkingBooking.Domain.Enums;

namespace CoworkingBooking.Application.DTOs;

public record BookingDto(
    int Id,
    int UserId,
    string UserFullName,
    int RoomId,
    string RoomName,
    DateTime StartTime,
    DateTime EndTime,
    BookingStatus Status,
    DateTime CreatedAt);

public record CreateBookingDto(
    int UserId,
    int RoomId,
    DateTime StartTime,
    DateTime EndTime);
