namespace CoworkingBooking.Application.DTOs;

public record AmenityDto(
    int Id,
    string Name,
    string Icon);

public record CreateAmenityDto(
    string Name,
    string Icon);

public record UpdateAmenityDto(
    string Name,
    string Icon);
