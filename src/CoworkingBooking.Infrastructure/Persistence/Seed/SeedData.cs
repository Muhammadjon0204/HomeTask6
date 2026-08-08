using CoworkingBooking.Domain.Entities;
using CoworkingBooking.Domain.Enums;

namespace CoworkingBooking.Infrastructure.Persistence.Seed;

public static class SeedData
{
    public static readonly Location[] Locations =
    {
        new()
        {
            Id = 1,
            City = "Ташкент",
            Address = "ул. Амира Темура, 15",
            Description = "Главный коворкинг в центре города, рядом с метро"
        },
        new()
        {
            Id = 2,
            City = "Самарканд",
            Address = "ул. Регистан, 5",
            Description = "Коворкинг рядом с историческим центром"
        }
    };

    public static readonly Room[] Rooms =
    {
        new()
        {
            Id = 1,
            LocationId = 1,
            Name = "Open Space A",
            Type = RoomType.OpenSpace,
            Capacity = 20,
            PricePerHour = 50000m
        },
        new()
        {
            Id = 2,
            LocationId = 1,
            Name = "Переговорная «Альфа»",
            Type = RoomType.MeetingRoom,
            Capacity = 6,
            PricePerHour = 120000m
        },
        new()
        {
            Id = 3,
            LocationId = 1,
            Name = "Личный кабинет 101",
            Type = RoomType.PrivateOffice,
            Capacity = 2,
            PricePerHour = 90000m
        },
        new()
        {
            Id = 4,
            LocationId = 2,
            Name = "Open Space B",
            Type = RoomType.OpenSpace,
            Capacity = 15,
            PricePerHour = 40000m
        },
        new()
        {
            Id = 5,
            LocationId = 2,
            Name = "Переговорная «Бета»",
            Type = RoomType.MeetingRoom,
            Capacity = 8,
            PricePerHour = 100000m
        }
    };

    public static readonly Amenity[] Amenities =
    {
        new() { Id = 1, Name = "Wi-Fi", Icon = "wifi" },
        new() { Id = 2, Name = "Проектор", Icon = "projector" },
        new() { Id = 3, Name = "Кофе", Icon = "coffee" }
    };

    public static readonly RoomAmenity[] RoomAmenities =
    {
        new() { RoomId = 1, AmenityId = 1 },
        new() { RoomId = 1, AmenityId = 3 },
        new() { RoomId = 2, AmenityId = 1 },
        new() { RoomId = 2, AmenityId = 2 },
        new() { RoomId = 3, AmenityId = 1 },
        new() { RoomId = 4, AmenityId = 1 },
        new() { RoomId = 4, AmenityId = 3 },
        new() { RoomId = 5, AmenityId = 1 },
        new() { RoomId = 5, AmenityId = 2 },
        new() { RoomId = 5, AmenityId = 3 }
    };
}
