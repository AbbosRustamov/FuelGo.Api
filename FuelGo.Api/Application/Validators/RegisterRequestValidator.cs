using FluentValidation;
using FuelGo.Api.Application.DTOs.Auth;

namespace FuelGo.Api.Application.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequestDto>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("To‘liq ism majburiy.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Telefon raqam majburiy.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Parol majburiy.")
            .MinimumLength(6).WithMessage("Parol kamida 6 ta belgidan iborat bo‘lishi kerak.");
    }
}