using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Data;
using MiniERP.Api.DTOs.Inventory;
using MiniERP.Api.Models;
using MiniERP.Api.Repositories;

namespace MiniERP.Api.Services;

public class InventoryService
{
    private const string ImportTransactionType = "IMPORT_STOCK";
    private const string ExportTransactionType = "EXPORT_STOCK";

    private readonly MiniErpDbContext _context;
    private readonly InventoryRepository _repository;


    public InventoryService(
        MiniErpDbContext context,
        InventoryRepository repository)
    {
        _context = context;
        _repository = repository;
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
            return null;


        return Map(inventory);
    }


    public async Task<InventoryResponseDto> Import(InventoryImportDto dto)
    {
        EnsurePositiveQuantity(dto.Quantity, "Import quantity");
        await EnsureProductExists(dto.ProductId);


        var inventory = await _repository.GetByProductId(dto.ProductId);
        var isNewInventory = inventory == null;

        if (isNewInventory)
        {
            inventory = new Inventory
            {
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            };
        }
        else
        {
            inventory!.Quantity += dto.Quantity;
        }


        EnsureInventoryIsNotNegative(inventory.Quantity);

        await SaveInventoryWithStockTransaction(
            inventory,
            CreateStockTransaction(
                dto.ProductId,
                ImportTransactionType,
                dto.Quantity),
            isNewInventory);


        var result = await _repository.GetByProductId(dto.ProductId);

        return Map(result!);
    }


    public async Task<InventoryResponseDto> Export(InventoryExportDto dto)
    {
        EnsurePositiveQuantity(dto.Quantity, "Export quantity");
        await EnsureProductExists(dto.ProductId);


        var inventory = await _repository.GetByProductId(dto.ProductId);

        if (inventory == null)
            throw new Exception("Inventory not found");


        if (inventory.Quantity < dto.Quantity)
            throw new Exception("Export quantity cannot exceed current inventory quantity");


        inventory.Quantity -= dto.Quantity;

        EnsureInventoryIsNotNegative(inventory.Quantity);

        await SaveInventoryWithStockTransaction(
            inventory,
            CreateStockTransaction(
                dto.ProductId,
                ExportTransactionType,
                dto.Quantity),
            isNewInventory: false);


        var result = await _repository.GetByProductId(dto.ProductId);

        return Map(result!);
    }


    public async Task<List<StockTransactionResponseDto>> GetStockTransactions()
    {
        var stockTransactions = await _repository.GetStockTransactions();


        return stockTransactions
            .Select(Map)
            .ToList();
    }


    private async Task EnsureProductExists(int productId)
    {
        var productExists = await _repository.ProductExists(productId);

        if (!productExists)
            throw new Exception("Product not found");
    }


    private void EnsurePositiveQuantity(int quantity, string fieldName)
    {
        if (quantity <= 0)
            throw new Exception($"{fieldName} must be greater than 0");
    }


    private void EnsureInventoryIsNotNegative(int quantity)
    {
        if (quantity < 0)
            throw new Exception("Inventory quantity cannot be negative");
    }


    private async Task SaveInventoryWithStockTransaction(
        Inventory inventory,
        StockTransaction stockTransaction,
        bool isNewInventory)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            if (isNewInventory)
                await _repository.Add(inventory);
            else
                await _repository.Update(inventory);

            await _repository.AddStockTransaction(stockTransaction);
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }


    private StockTransaction CreateStockTransaction(
        int productId,
        string transactionType,
        int quantity)
    {
        return new StockTransaction
        {
            ProductId = productId,
            TransactionType = transactionType,
            Quantity = quantity
        };
    }


    private InventoryResponseDto Map(Inventory inventory)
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


    private StockTransactionResponseDto Map(StockTransaction stockTransaction)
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
