using CoworkingBooking.Domain.Common;
using CoworkingBooking.Domain.Enums;
using CoworkingBooking.Domain.Exceptions;

namespace CoworkingBooking.Domain.Entities;

public class Booking : BaseEntity
{
    public int UserId { get; set; }
    public int RoomId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public BookingStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public User User { get; set; } = null!;
    public Room Room { get; set; } = null!;

    public static Booking Create(int userId, int roomId, DateTime startTime, DateTime endTime)
    {
        if (endTime <= startTime)
        {
            throw new InvalidBookingPeriodException();
        }

        return new Booking
        {
            UserId = userId,
            RoomId = roomId,
            StartTime = startTime,
            EndTime = endTime,
            Status = BookingStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
    }

    public bool CanBeCancelled()
    {
        return Status is BookingStatus.Pending or BookingStatus.Confirmed;
    }
}
