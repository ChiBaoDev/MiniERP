using FluentValidation;
using MiniERP.Api.DTOs.Products;

namespace MiniERP.Api.Validators;

public class ProductValidator
    : AbstractValidator<ProductCreateDto>
{
    public ProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Product name is required");


        RuleFor(x => x.Sku)
            .NotEmpty()
            .WithMessage("SKU is required");


        RuleFor(x => x.CostPrice)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Cost price must be greater than or equal to 0");


        RuleFor(x => x.SellingPrice)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Selling price must be greater than or equal to 0");


        RuleFor(x => x.SellingPrice)
            .GreaterThanOrEqualTo(x => x.CostPrice)
            .WithMessage("Selling price must be greater than or equal to cost price");


        RuleFor(x => x.CategoryId)
            .GreaterThan(0)
            .WithMessage("Category is required");


        RuleFor(x => x.UnitId)
            .GreaterThan(0)
            .WithMessage("Unit is required");
    }
}

public class ProductUpdateValidator
    : AbstractValidator<ProductUpdateDto>
{
    public ProductUpdateValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Product name is required");


        RuleFor(x => x.Sku)
            .NotEmpty()
            .WithMessage("SKU is required");


        RuleFor(x => x.CostPrice)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Cost price must be greater than or equal to 0");


        RuleFor(x => x.SellingPrice)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Selling price must be greater than or equal to 0");


        RuleFor(x => x.SellingPrice)
            .GreaterThanOrEqualTo(x => x.CostPrice)
            .WithMessage("Selling price must be greater than or equal to cost price");


        RuleFor(x => x.CategoryId)
            .GreaterThan(0)
            .WithMessage("Category is required");


        RuleFor(x => x.UnitId)
            .GreaterThan(0)
            .WithMessage("Unit is required");
    }
}
