using CoworkingBooking.Domain.Common;

namespace CoworkingBooking.Domain.Entities;

public class Location : BaseEntity
{
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}
