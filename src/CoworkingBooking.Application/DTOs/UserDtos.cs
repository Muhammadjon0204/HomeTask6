namespace CoworkingBooking.Application.DTOs;

public record UserDto(
    int Id,
    string FullName,
    string Email,
    string PhoneNumber,
    DateTime RegisteredAt);

public record CreateUserDto(
    string FullName,
    string Email,
    string PhoneNumber);

public record UpdateUserDto(
    string FullName,
    string Email,
    string PhoneNumber);
