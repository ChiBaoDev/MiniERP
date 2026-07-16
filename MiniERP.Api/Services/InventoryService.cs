using MiniERP.Api.DTOs.Inventory;
using MiniERP.Api.Models;
using MiniERP.Api.Repositories;

namespace MiniERP.Api.Services;

public class InventoryService
{
    private const string ImportTransactionType = "IMPORT";
    private const string ExportTransactionType = "EXPORT";

    private readonly InventoryRepository _repository;


    public InventoryService(InventoryRepository repository)
    {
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
        if (dto.Quantity <= 0)
            throw new Exception("Import quantity must be greater than 0");


        var productExists = await _repository.ProductExists(dto.ProductId);

        if (!productExists)
            throw new Exception("Product not found");


        var inventory = await _repository.GetByProductId(dto.ProductId);

        if (inventory == null)
        {
            inventory = new Inventory
            {
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            };

            await _repository.Add(inventory);
        }
        else
        {
            inventory.Quantity += dto.Quantity;

            await _repository.Update(inventory);
        }


        await _repository.AddStockTransaction(new StockTransaction
        {
            ProductId = dto.ProductId,
            TransactionType = ImportTransactionType,
            Quantity = dto.Quantity
        });


        var result = await _repository.GetByProductId(dto.ProductId);

        return Map(result!);
    }


    public async Task<InventoryResponseDto> Export(InventoryExportDto dto)
    {
        if (dto.Quantity <= 0)
            throw new Exception("Export quantity must be greater than 0");


        var inventory = await _repository.GetByProductId(dto.ProductId);

        if (inventory == null)
            throw new Exception("Inventory not found");


        if (inventory.Quantity < dto.Quantity)
            throw new Exception("Not enough inventory quantity");


        inventory.Quantity -= dto.Quantity;

        await _repository.Update(inventory);


        await _repository.AddStockTransaction(new StockTransaction
        {
            ProductId = dto.ProductId,
            TransactionType = ExportTransactionType,
            Quantity = dto.Quantity
        });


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
            CreatedAt = stockTransaction.CreatedAt
        };
    }
}
