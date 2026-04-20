using FluentValidation;
using FuelGo.Api.Application.DTOs.Operators;

namespace FuelGo.Api.Application.Validators;

public class AssignOperatorValidator : AbstractValidator<AssignOperatorDto>
{
    public AssignOperatorValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId majburiy.");

        RuleFor(x => x.StationId)
            .GreaterThan(0).WithMessage("StationId 0 dan katta bo‘lishi kerak.");
    }
}