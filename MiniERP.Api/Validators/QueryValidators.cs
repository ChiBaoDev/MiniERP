using FluentValidation;
using MiniERP.Api.Common;
using MiniERP.Api.DTOs.Customers;
using MiniERP.Api.DTOs.Products;
using MiniERP.Api.DTOs.PurchaseOrders;
using MiniERP.Api.DTOs.SalesOrders;
using MiniERP.Api.DTOs.Suppliers;

namespace MiniERP.Api.Validators;

public class ProductQueryValidator
    : AbstractValidator<ProductQueryDto>
{
    public ProductQueryValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(150)
            .WithMessage("Search must not exceed 150 characters");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0)
            .When(x => x.CategoryId.HasValue)
            .WithMessage("Category id must be greater than 0");

        ApplyPaginationRules();
    }

    private void ApplyPaginationRules()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Page must be greater than 0");

        RuleFor(x => x.Limit)
            .InclusiveBetween(1, PaginationDefaults.MaxPageSize)
            .WithMessage($"Limit must be between 1 and {PaginationDefaults.MaxPageSize}");
    }
}

public class CustomerQueryValidator
    : AbstractValidator<CustomerQueryDto>
{
    public CustomerQueryValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(150)
            .WithMessage("Search must not exceed 150 characters");

        ApplyPaginationRules();
    }

    private void ApplyPaginationRules()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Page must be greater than 0");

        RuleFor(x => x.Limit)
            .InclusiveBetween(1, PaginationDefaults.MaxPageSize)
            .WithMessage($"Limit must be between 1 and {PaginationDefaults.MaxPageSize}");
    }
}

public class SupplierQueryValidator
    : AbstractValidator<SupplierQueryDto>
{
    public SupplierQueryValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(150)
            .WithMessage("Search must not exceed 150 characters");

        ApplyPaginationRules();
    }

    private void ApplyPaginationRules()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Page must be greater than 0");

        RuleFor(x => x.Limit)
            .InclusiveBetween(1, PaginationDefaults.MaxPageSize)
            .WithMessage($"Limit must be between 1 and {PaginationDefaults.MaxPageSize}");
    }
}

public class SalesOrderQueryValidator
    : AbstractValidator<SalesOrderQueryDto>
{
    public SalesOrderQueryValidator()
    {
        RuleFor(x => x.Status)
            .Must(BeAValidOrderStatus)
            .When(x => !string.IsNullOrWhiteSpace(x.Status))
            .WithMessage("Status must be Pending, Confirmed, Completed, or Cancelled");

        RuleFor(x => x)
            .Must(HaveValidDateRange)
            .WithMessage("From date must be less than or equal to to date");

        ApplyPaginationRules();
    }

    private void ApplyPaginationRules()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Page must be greater than 0");

        RuleFor(x => x.Limit)
            .InclusiveBetween(1, PaginationDefaults.MaxPageSize)
            .WithMessage($"Limit must be between 1 and {PaginationDefaults.MaxPageSize}");
    }

    private static bool BeAValidOrderStatus(string? status)
    {
        return status == OrderStatuses.Pending
            || status == OrderStatuses.Confirmed
            || status == OrderStatuses.Completed
            || status == OrderStatuses.Cancelled;
    }

    private static bool HaveValidDateRange(SalesOrderQueryDto query)
    {
        return !query.FromDate.HasValue
            || !query.ToDate.HasValue
            || query.FromDate.Value <= query.ToDate.Value;
    }
}

public class PurchaseOrderQueryValidator
    : AbstractValidator<PurchaseOrderQueryDto>
{
    public PurchaseOrderQueryValidator()
    {
        RuleFor(x => x.Status)
            .Must(BeAValidOrderStatus)
            .When(x => !string.IsNullOrWhiteSpace(x.Status))
            .WithMessage("Status must be Pending, Confirmed, Completed, or Cancelled");

        RuleFor(x => x)
            .Must(HaveValidDateRange)
            .WithMessage("From date must be less than or equal to to date");

        ApplyPaginationRules();
    }

    private void ApplyPaginationRules()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Page must be greater than 0");

        RuleFor(x => x.Limit)
            .InclusiveBetween(1, PaginationDefaults.MaxPageSize)
            .WithMessage($"Limit must be between 1 and {PaginationDefaults.MaxPageSize}");
    }

    private static bool BeAValidOrderStatus(string? status)
    {
        return status == OrderStatuses.Pending
            || status == OrderStatuses.Confirmed
            || status == OrderStatuses.Completed
            || status == OrderStatuses.Cancelled;
    }

    private static bool HaveValidDateRange(PurchaseOrderQueryDto query)
    {
        return !query.FromDate.HasValue
            || !query.ToDate.HasValue
            || query.FromDate.Value <= query.ToDate.Value;
    }
}
