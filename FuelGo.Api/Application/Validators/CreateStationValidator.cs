using FluentValidation;
using FuelGo.Api.Application.DTOs.Stations;

namespace FuelGo.Api.Application.Validators;

public class CreateStationValidator : AbstractValidator<CreateStationDto>
{
    public CreateStationValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Station nomi majburiy.")
            .MaximumLength(150);

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Address majburiy.")
            .MaximumLength(300);

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90).WithMessage("Latitude noto‘g‘ri.");

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180).WithMessage("Longitude noto‘g‘ri.");
    }
}