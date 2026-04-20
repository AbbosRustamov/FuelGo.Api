using FluentValidation;
using FuelGo.Api.Application.DTOs.Stations;

namespace FuelGo.Api.Application.Validators;

public class RankedStationsFilterValidator : AbstractValidator<RankedStationsFilterDto>
{
    public RankedStationsFilterValidator()
    {
        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90);

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180);

        RuleFor(x => x.FuelTypeId)
            .GreaterThan(0);

        RuleFor(x => x.Take)
            .GreaterThan(0)
            .LessThanOrEqualTo(50);

        RuleFor(x => x.Status)
            .InclusiveBetween(0, 2)
            .When(x => x.Status.HasValue);

        RuleFor(x => x.MaxPrice)
            .GreaterThan(0)
            .When(x => x.MaxPrice.HasValue);
    }
}