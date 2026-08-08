using CoworkingBooking.Application.DTOs;
using FluentValidation;

namespace CoworkingBooking.Application.Validators;

public class CreateBookingDtoValidator : AbstractValidator<CreateBookingDto>
{
    public CreateBookingDtoValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0);
        RuleFor(x => x.RoomId).GreaterThan(0);
        RuleFor(x => x.EndTime).GreaterThan(x => x.StartTime)
            .WithMessage("Время окончания брони должно быть позже времени начала.");
        RuleFor(x => x.StartTime).GreaterThanOrEqualTo(DateTime.UtcNow.AddMinutes(-1))
            .WithMessage("Нельзя создать бронь в прошлом.");
    }
}
