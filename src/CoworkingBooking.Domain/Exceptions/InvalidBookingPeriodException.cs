namespace CoworkingBooking.Domain.Exceptions;

public class InvalidBookingPeriodException : DomainException
{
    public InvalidBookingPeriodException()
        : base("Время окончания брони должно быть позже времени начала.")
    {
    }
}
