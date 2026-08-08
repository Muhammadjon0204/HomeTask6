using CoworkingBooking.Domain.Common;

namespace CoworkingBooking.Domain.Entities;

public class User : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
