using CoworkingBooking.Application.DTOs;
using FluentValidation;

namespace CoworkingBooking.Application.Validators;

public class CreateRoomDtoValidator : AbstractValidator<CreateRoomDto>
{
    public CreateRoomDtoValidator()
    {
        RuleFor(x => x.LocationId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.Capacity).GreaterThan(0);
        RuleFor(x => x.PricePerHour).GreaterThan(0);
        RuleForEach(x => x.AmenityIds).GreaterThan(0);
    }
}

public class UpdateRoomDtoValidator : AbstractValidator<UpdateRoomDto>
{
    public UpdateRoomDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.Capacity).GreaterThan(0);
        RuleFor(x => x.PricePerHour).GreaterThan(0);
        RuleForEach(x => x.AmenityIds).GreaterThan(0);
    }
}

public class RoomAvailabilityQueryValidator : AbstractValidator<RoomAvailabilityQuery>
{
    public RoomAvailabilityQueryValidator()
    {
        RuleFor(x => x.EndTime).GreaterThan(x => x.StartTime)
            .WithMessage("Время окончания должно быть позже времени начала.");
        RuleFor(x => x.Capacity).GreaterThan(0).When(x => x.Capacity.HasValue);
        RuleFor(x => x.LocationId).GreaterThan(0).When(x => x.LocationId.HasValue);
    }
}
