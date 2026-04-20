using FluentValidation;
using FuelGo.Api.Application.DTOs.Auth;

namespace FuelGo.Api.Application.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequestDto>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Telefon raqam majburiy.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Parol majburiy.");
    }
}