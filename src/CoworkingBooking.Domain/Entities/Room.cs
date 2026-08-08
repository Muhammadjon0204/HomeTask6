using CoworkingBooking.Domain.Common;
using CoworkingBooking.Domain.Enums;

namespace CoworkingBooking.Domain.Entities;

public class Room : BaseEntity
{
    public int LocationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public RoomType Type { get; set; }
    public int Capacity { get; set; }
    public decimal PricePerHour { get; set; }

    public Location Location { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<RoomAmenity> RoomAmenities { get; set; } = new List<RoomAmenity>();
}
