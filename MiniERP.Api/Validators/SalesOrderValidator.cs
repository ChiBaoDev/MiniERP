using FluentValidation;
using MiniERP.Api.DTOs.SalesOrders;
using MiniERP.Api.Repositories;

namespace MiniERP.Api.Validators;

public class SalesOrderValidator
    : AbstractValidator<SalesOrderCreateDto>
{
    private readonly SalesOrderRepository _salesOrderRepository;
    private readonly InventoryRepository _inventoryRepository;

    public SalesOrderValidator(
        SalesOrderRepository salesOrderRepository,
        InventoryRepository inventoryRepository)
    {
        _salesOrderRepository = salesOrderRepository;
        _inventoryRepository = inventoryRepository;

        RuleFor(x => x.CustomerId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .WithMessage("Customer is required")
            .MustAsync(CustomerExists)
            .WithMessage("Customer not found or inactive");

        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("Sales order must have at least one item");

        RuleForEach(x => x.Items)
            .SetValidator(new SalesOrderItemValidator(_salesOrderRepository));

        RuleFor(x => x.Items)
            .MustAsync(HaveEnoughInventory)
            .When(x => x.Items != null
                && x.Items.Count > 0
                && x.Items.All(item => item.ProductId > 0 && item.Quantity > 0))
            .WithMessage("Not enough inventory");
    }

    private async Task<bool> CustomerExists(
        int customerId,
        CancellationToken cancellationToken)
    {
        return await _salesOrderRepository.CustomerExists(customerId);
    }

    private async Task<bool> HaveEnoughInventory(
        List<SalesOrderItemCreateDto> items,
        CancellationToken cancellationToken)
    {
        var productGroups = items
            .GroupBy(item => item.ProductId)
            .ToList();
        var productIds = productGroups
            .Select(group => group.Key)
            .ToList();
        var inventories = await _inventoryRepository.GetByProductIds(productIds);
        var inventoriesByProductId = inventories.ToDictionary(inventory => inventory.ProductId);

        foreach (var productGroup in productGroups)
        {
            if (!inventoriesByProductId.TryGetValue(productGroup.Key, out var inventory))
            {
                return false;
            }

            var totalQuantity = productGroup.Sum(item => item.Quantity);

            if (inventory.Quantity < totalQuantity)
            {
                return false;
            }
        }

        return true;
    }
}

public class SalesOrderItemValidator
    : AbstractValidator<SalesOrderItemCreateDto>
{
    private readonly SalesOrderRepository _salesOrderRepository;

    public SalesOrderItemValidator(SalesOrderRepository salesOrderRepository)
    {
        _salesOrderRepository = salesOrderRepository;

        RuleFor(x => x.ProductId)
            .Cascade(CascadeMode.Stop)
            .GreaterThan(0)
            .WithMessage("Product is required")
            .MustAsync(ProductExistsAndActive)
            .WithMessage("Product not found or inactive");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than 0");
    }

    private async Task<bool> ProductExistsAndActive(
        int productId,
        CancellationToken cancellationToken)
    {
        var product = await _salesOrderRepository.GetProduct(productId);

        return product != null;
    }
}
