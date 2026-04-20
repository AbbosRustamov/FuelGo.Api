using FluentValidation;
using FuelGo.Api.Application.DTOs.Stations;

namespace FuelGo.Api.Application.Validators;

public class UpdateQueueValidator : AbstractValidator<UpdateQueueDto>
{
    public UpdateQueueValidator()
    {
        RuleFor(x => x.FuelTypeId)
            .GreaterThan(0).WithMessage("FuelTypeId majburiy.");

        RuleFor(x => x.QueueLength)
            .GreaterThanOrEqualTo(0).WithMessage("QueueLength 0 dan kichik bo‘lmasligi kerak.");
    }
}