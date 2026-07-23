using FluentValidation;
using MiniERP.Api.Common;
using MiniERP.Api.DTOs.Inventory;

namespace MiniERP.Api.Validators;

public class InventoryImportValidator
    : AbstractValidator<InventoryImportDto>
{
    public InventoryImportValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .WithMessage("Product is required");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Import quantity must be greater than 0");

        RuleFor(x => x.Reason)
            .MaximumLength(255)
            .WithMessage("Reason must not exceed 255 characters");

        RuleFor(x => x.Note)
            .MaximumLength(500)
            .WithMessage("Note must not exceed 500 characters");
    }
}

public class InventoryExportValidator
    : AbstractValidator<InventoryExportDto>
{
    public InventoryExportValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .WithMessage("Product is required");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Export quantity must be greater than 0");

        RuleFor(x => x.Reason)
            .MaximumLength(255)
            .WithMessage("Reason must not exceed 255 characters");

        RuleFor(x => x.Note)
            .MaximumLength(500)
            .WithMessage("Note must not exceed 500 characters");
    }
}

public class StockTransactionQueryValidator
    : AbstractValidator<StockTransactionQueryDto>
{
    public StockTransactionQueryValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .When(x => x.ProductId.HasValue)
            .WithMessage("Product id must be greater than 0");

        RuleFor(x => x.TransactionType)
            .Must(BeAValidTransactionType)
            .When(x => !string.IsNullOrWhiteSpace(x.TransactionType))
            .WithMessage("Transaction type must be IMPORT_STOCK or EXPORT_STOCK");

        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Page must be greater than 0");

        RuleFor(x => x.Limit)
            .InclusiveBetween(1, PaginationDefaults.MaxPageSize)
            .WithMessage($"Limit must be between 1 and {PaginationDefaults.MaxPageSize}");

        RuleFor(x => x)
            .Must(x => !x.FromDate.HasValue
                || !x.ToDate.HasValue
                || x.FromDate.Value <= x.ToDate.Value)
            .WithMessage("From date must be less than or equal to to date");
    }

    private static bool BeAValidTransactionType(string? transactionType)
    {
        return transactionType == StockTransactionTypes.ImportStock
            || transactionType == StockTransactionTypes.ExportStock;
    }
}
