using CoworkingBooking.Domain.Enums;

namespace CoworkingBooking.Application.DTOs;

public record RoomDto(
    int Id,
    int LocationId,
    string LocationCity,
    string Name,
    RoomType Type,
    int Capacity,
    decimal PricePerHour,
    IReadOnlyList<AmenityDto> Amenities);

public record CreateRoomDto(
    int LocationId,
    string Name,
    RoomType Type,
    int Capacity,
    decimal PricePerHour,
    IReadOnlyList<int> AmenityIds);

public record UpdateRoomDto(
    string Name,
    RoomType Type,
    int Capacity,
    decimal PricePerHour,
    IReadOnlyList<int> AmenityIds);

public record RoomAvailabilityQuery(
    DateOnly Date,
    TimeOnly StartTime,
    TimeOnly EndTime,
    int? Capacity,
    int? LocationId);
