using FluentValidation;
using FuelGo.Api.Application.DTOs.Stations;

namespace FuelGo.Api.Application.Validators;

public class UpdateFuelValidator : AbstractValidator<UpdateFuelDto>
{
    public UpdateFuelValidator()
    {
        RuleFor(x => x.FuelTypeId)
            .GreaterThan(0)
            .WithMessage("FuelTypeId 0 dan katta bo‘lishi kerak.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Narx manfiy bo‘lishi mumkin emas.");

        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Fuel status noto‘g‘ri.");
    }
}