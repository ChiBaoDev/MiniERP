using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Common;
using MiniERP.Api.Data;
using MiniERP.Api.DTOs.Inventory;
using MiniERP.Api.Models;
using MiniERP.Api.Repositories;

namespace MiniERP.Api.Services;

public class InventoryService
{
    private const int MaxSaveAttempts = 2;

    private readonly MiniErpDbContext _context;
    private readonly InventoryRepository _repository;
    private readonly ILogger<InventoryService> _logger;

    public InventoryService(
        MiniErpDbContext context,
        InventoryRepository repository,
        ILogger<InventoryService> logger)
    {
        _context = context;
        _repository = repository;
        _logger = logger;
    }

    public async Task<List<InventoryResponseDto>> GetAll()
    {
        var inventories = await _repository.GetAll();

        return inventories
            .Select(Map)
            .ToList();
    }

    public async Task<InventoryResponseDto?> GetByProductId(int productId)
    {
        var inventory = await _repository.GetByProductId(productId);

        if (inventory == null)
        {
            return null;
        }

        return Map(inventory);
    }

    public async Task<InventoryResponseDto> Import(InventoryImportDto dto)
    {
        EnsurePositiveQuantity(
            dto.Quantity,
            "Import quantity");

        return await ApplyStockChange(
            dto.ProductId,
            dto.Quantity,
            StockTransactionTypes.ImportStock,
            NormalizeOptional(dto.Reason) ?? "Manual inventory import",
            NormalizeOptional(dto.Note));
    }

    public async Task<InventoryResponseDto> Export(InventoryExportDto dto)
    {
        EnsurePositiveQuantity(
            dto.Quantity,
            "Export quantity");

        return await ApplyStockChange(
            dto.ProductId,
            -dto.Quantity,
            StockTransactionTypes.ExportStock,
            NormalizeOptional(dto.Reason) ?? "Manual inventory export",
            NormalizeOptional(dto.Note));
    }

    public async Task<PagedResponse<StockTransactionResponseDto>> GetStockTransactions(
        StockTransactionQueryDto? query = null)
    {
        query ??= new StockTransactionQueryDto();

        var currentPage = query.Page < PaginationDefaults.DefaultPage
            ? PaginationDefaults.DefaultPage
            : query.Page;
        var pageSize = query.Limit < 1
            ? PaginationDefaults.DefaultPageSize
            : Math.Min(query.Limit, PaginationDefaults.MaxPageSize);
        var skip = (currentPage - 1) * pageSize;
        var transactionType = NormalizeOptional(query.TransactionType);

        var totalItems = await _repository.GetStockTransactionsTotalCount(
            query.ProductId,
            transactionType,
            query.FromDate,
            query.ToDate);

        var stockTransactions = await _repository.GetStockTransactions(
            query.ProductId,
            transactionType,
            query.FromDate,
            query.ToDate,
            skip,
            pageSize);

        var items = stockTransactions
            .Select(Map)
            .ToList();

        return CreatePagedResponse(
            items,
            totalItems,
            currentPage,
            pageSize);
    }

    private async Task<InventoryResponseDto> ApplyStockChange(
        int productId,
        int quantityDelta,
        string transactionType,
        string reason,
        string? note)
    {
        await EnsureProductExists(productId);

        for (var attempt = 1; attempt <= MaxSaveAttempts; attempt++)
        {
            try
            {
                return await SaveStockChange(
                    productId,
                    quantityDelta,
                    transactionType,
                    reason,
                    note);
            }
            catch (DbUpdateException exception) when (attempt < MaxSaveAttempts)
            {
                _logger.LogWarning(
                    exception,
                    "Retrying inventory {TransactionType} for product {ProductId} after a database update conflict",
                    transactionType,
                    productId);
            }
        }

        throw new InvalidOperationException("Inventory stock change failed unexpectedly");
    }

    private async Task<InventoryResponseDto> SaveStockChange(
        int productId,
        int quantityDelta,
        string transactionType,
        string reason,
        string? note)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var inventory = await _repository.GetByProductIdForUpdate(productId);
            var isNewInventory = inventory == null;
            var stockBefore = inventory?.Quantity ?? 0;
            var stockAfter = stockBefore + quantityDelta;
            var now = DateTime.UtcNow;

            EnsureInventoryIsNotNegative(stockAfter);

            if (isNewInventory)
            {
                inventory = new Inventory
                {
                    ProductId = productId,
                    Quantity = stockAfter,
                    CreatedAt = now,
                    UpdatedAt = now
                };

                _repository.AddForSave(inventory);
            }
            else
            {
                inventory!.Quantity = stockAfter;
                inventory.UpdatedAt = now;

                _repository.UpdateForSave(inventory);
            }

            _repository.AddStockTransactionForSave(
                CreateStockTransaction(
                    productId,
                    transactionType,
                    Math.Abs(quantityDelta),
                    stockBefore,
                    stockAfter,
                    reason,
                    note,
                    now));

            await _repository.SaveChanges();
            await transaction.CommitAsync();

            _logger.LogInformation(
                "Completed inventory {TransactionType} for product {ProductId}: {StockBefore} -> {StockAfter}",
                transactionType,
                productId,
                stockBefore,
                stockAfter);
        }
        catch
        {
            await transaction.RollbackAsync();
            _context.ChangeTracker.Clear();

            throw;
        }

        var result = await _repository.GetByProductId(productId);

        if (result == null)
        {
            throw new NotFoundException("Inventory not found");
        }

        return Map(result);
    }

    private async Task EnsureProductExists(int productId)
    {
        var productExists = await _repository.ProductExists(productId);

        if (!productExists)
        {
            throw new NotFoundException("Product not found or inactive");
        }
    }

    private static void EnsurePositiveQuantity(
        int quantity,
        string fieldName)
    {
        if (quantity <= 0)
        {
            throw new BadRequestException($"{fieldName} must be greater than 0");
        }
    }

    private static void EnsureInventoryIsNotNegative(int quantity)
    {
        if (quantity < 0)
        {
            throw new BadRequestException("Export quantity cannot exceed current inventory quantity");
        }
    }

    private static StockTransaction CreateStockTransaction(
        int productId,
        string transactionType,
        int quantity,
        int stockBefore,
        int stockAfter,
        string reason,
        string? note,
        DateTime createdAt)
    {
        return new StockTransaction
        {
            ProductId = productId,
            TransactionType = transactionType,
            Quantity = quantity,
            ReferenceType = StockReferenceTypes.ManualAdjustment,
            StockBefore = stockBefore,
            StockAfter = stockAfter,
            Reason = reason,
            Note = note,
            CreatedAt = createdAt
        };
    }

    private static PagedResponse<StockTransactionResponseDto> CreatePagedResponse(
        List<StockTransactionResponseDto> items,
        int totalItems,
        int currentPage,
        int pageSize)
    {
        return new PagedResponse<StockTransactionResponseDto>
        {
            Items = items,
            TotalItems = totalItems,
            TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize),
            CurrentPage = currentPage,
            PageSize = pageSize
        };
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    private static InventoryResponseDto Map(Inventory inventory)
    {
        return new InventoryResponseDto
        {
            Id = inventory.Id,
            ProductId = inventory.ProductId,
            ProductName = inventory.Product?.Name ?? string.Empty,
            Sku = inventory.Product?.Sku ?? string.Empty,
            Quantity = inventory.Quantity
        };
    }

    private static StockTransactionResponseDto Map(StockTransaction stockTransaction)
    {
        return new StockTransactionResponseDto
        {
            Id = stockTransaction.Id,
            ProductId = stockTransaction.ProductId,
            ProductName = stockTransaction.Product?.Name ?? string.Empty,
            Sku = stockTransaction.Product?.Sku ?? string.Empty,
            TransactionType = stockTransaction.TransactionType,
            Quantity = stockTransaction.Quantity,
            ReferenceType = stockTransaction.ReferenceType,
            ReferenceId = stockTransaction.ReferenceId,
            StockBefore = stockTransaction.StockBefore,
            StockAfter = stockTransaction.StockAfter,
            Reason = stockTransaction.Reason,
            Note = stockTransaction.Note,
            CreatedAt = stockTransaction.CreatedAt
        };
    }
}
