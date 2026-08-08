namespace CoworkingBooking.Application.Common;

public static class Errors
{
    public static class User
    {
        public static Error NotFound(int id) => Error.NotFound(
            "User.NotFound", $"Пользователь с идентификатором '{id}' не найден.");

        public static Error EmailAlreadyExists(string email) => Error.Conflict(
            "User.EmailAlreadyExists", $"Пользователь с email '{email}' уже зарегистрирован.");
    }

    public static class Location
    {
        public static Error NotFound(int id) => Error.NotFound(
            "Location.NotFound", $"Локация с идентификатором '{id}' не найдена.");
    }

    public static class Room
    {
        public static Error NotFound(int id) => Error.NotFound(
            "Room.NotFound", $"Комната с идентификатором '{id}' не найдена.");

        public static Error InvalidAmenity(int amenityId) => Error.Validation(
            "Room.InvalidAmenity", $"Удобство с идентификатором '{amenityId}' не найдено.");
    }

    public static class Amenity
    {
        public static Error NotFound(int id) => Error.NotFound(
            "Amenity.NotFound", $"Удобство с идентификатором '{id}' не найдено.");
    }

    public static class Booking
    {
        public static Error NotFound(int id) => Error.NotFound(
            "Booking.NotFound", $"Бронь с идентификатором '{id}' не найдена.");

        public static readonly Error RoomAlreadyBooked = Error.Conflict(
            "Booking.RoomAlreadyBooked", "Комната уже забронирована на это время.");

        public static readonly Error InvalidPeriod = Error.Validation(
            "Booking.InvalidPeriod", "Время окончания брони должно быть позже времени начала.");

        public static readonly Error CannotCancel = Error.Conflict(
            "Booking.CannotCancel", "Отменить можно только бронь со статусом 'Pending' или 'Confirmed'.");
    }
}
