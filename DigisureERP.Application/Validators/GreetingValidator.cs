using FluentValidation;
using DigisureERP.Application.DTOs;

namespace DigisureERP.Application.Validators;

public class GreetingValidator : AbstractValidator<CreateGreetingDto>
{
    public GreetingValidator()
    {
        RuleFor(x => x.Message).NotEmpty().MaximumLength(300);
    }
}
