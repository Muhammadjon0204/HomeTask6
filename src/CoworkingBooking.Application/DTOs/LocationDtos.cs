namespace CoworkingBooking.Application.DTOs;

public record LocationDto(
    int Id,
    string City,
    string Address,
    string Description);

public record CreateLocationDto(
    string City,
    string Address,
    string Description);

public record UpdateLocationDto(
    string City,
    string Address,
    string Description);
