using FluentValidation;
using MiniERP.Api.DTOs.Customers;

namespace MiniERP.Api.Validators;


public class CustomerValidator 
    : AbstractValidator<CustomerCreateDto>
{
    public CustomerValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Customer name is required");


        RuleFor(x => x.Email)
            .EmailAddress()
            .When(x => !string.IsNullOrEmpty(x.Email))
            .WithMessage("Invalid email format");
    }
}