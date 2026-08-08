using CoworkingBooking.Application.DTOs;
using FluentValidation;

namespace CoworkingBooking.Application.Validators;

public class CreateAmenityDtoValidator : AbstractValidator<CreateAmenityDto>
{
    public CreateAmenityDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Icon).NotEmpty().MaximumLength(50);
    }
}

public class UpdateAmenityDtoValidator : AbstractValidator<UpdateAmenityDto>
{
    public UpdateAmenityDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Icon).NotEmpty().MaximumLength(50);
    }
}
