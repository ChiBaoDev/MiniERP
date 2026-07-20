using FluentValidation;
using MiniERP.Api.DTOs.Units;

namespace MiniERP.Api.Validators;

public class UnitValidator
    : AbstractValidator<UnitCreateDto>
{
    public UnitValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Unit name is required");
    }
}

public class UnitUpdateValidator
    : AbstractValidator<UnitUpdateDto>
{
    public UnitUpdateValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Unit name is required");
    }
}
