using FluentValidation;
using MiniERP.Api.DTOs.PurchaseOrders;

namespace MiniERP.Api.Validators;

public class PurchaseOrderValidator
    : AbstractValidator<PurchaseOrderCreateDto>
{
    public PurchaseOrderValidator()
    {
        RuleFor(x => x.SupplierId)
            .GreaterThan(0)
            .WithMessage("Supplier is required");

        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("Purchase order must have at least one item");

        RuleFor(x => x.Items)
            .Must(HaveSamePriceForDuplicateProducts)
            .When(x => x.Items.Count > 0)
            .WithMessage("Duplicate purchase order items for the same product must use the same price");

        RuleForEach(x => x.Items)
            .SetValidator(new PurchaseOrderItemValidator());
    }

    private static bool HaveSamePriceForDuplicateProducts(List<PurchaseOrderItemCreateDto> items)
    {
        return items
            .GroupBy(item => item.ProductId)
            .All(group => group
                .Select(item => item.Price)
                .Distinct()
                .Count() == 1);
    }
}

public class PurchaseOrderItemValidator
    : AbstractValidator<PurchaseOrderItemCreateDto>
{
    public PurchaseOrderItemValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .WithMessage("Product is required");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than 0");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0)
            .WithMessage("UnitPrice must be greater than or equal to 0");
    }
}
