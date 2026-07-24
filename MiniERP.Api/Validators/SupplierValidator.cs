using FluentValidation;
using MiniERP.Api.DTOs.Suppliers;

namespace MiniERP.Api.Validators;


public class SupplierValidator 
    : AbstractValidator<SupplierCreateDto>
{
    public SupplierValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Supplier name is required");


        RuleFor(x => x.Email)
            .EmailAddress()
            .When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Invalid email format");
    }
}