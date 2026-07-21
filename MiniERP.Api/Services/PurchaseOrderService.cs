using MiniERP.Api.Common;
using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Data;
using MiniERP.Api.DTOs.PurchaseOrders;
using MiniERP.Api.Models;
using MiniERP.Api.Repositories;

namespace MiniERP.Api.Services;

public class PurchaseOrderService
{
    private const string PendingStatus = "Pending";
    private const string ConfirmedStatus = "Confirmed";
    private const string CancelledStatus = "Cancelled";
    private const string ImportTransactionType = "IMPORT_STOCK";

    private readonly MiniErpDbContext _context;
    private readonly PurchaseOrderRepository _repository;
    private readonly InventoryRepository _inventoryRepository;


    public PurchaseOrderService(
        MiniErpDbContext context,
        PurchaseOrderRepository repository,
        InventoryRepository inventoryRepository)
    {
        _context = context;
        _repository = repository;
        _inventoryRepository = inventoryRepository;
    }


    public async Task<PurchaseOrderResponseDto> Create(PurchaseOrderCreateDto dto)
    {
        await EnsureSupplierExists(dto.SupplierId);
        await EnsureValidItems(dto.Items);


        var purchaseOrder = new PurchaseOrder
        {
            SupplierId = dto.SupplierId,
            OrderDate = DateTime.UtcNow,
            Status = PendingStatus,
            PurchaseOrderItems = dto.Items
                .Select(item => new PurchaseOrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Price
                })
                .ToList()
        };


        var createdPurchaseOrder = await _repository.Create(purchaseOrder);
        var result = await _repository.GetById(createdPurchaseOrder.Id);

        return Map(result!);
    }


    public async Task<PagedResponse<PurchaseOrderResponseDto>> GetAll(PurchaseOrderQueryDto? query = null)
    {
        query ??= new PurchaseOrderQueryDto();

        var currentPage = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.Limit < 1 ? 10 : query.Limit;
        var skip = (currentPage - 1) * pageSize;

        var totalItems = await _repository.GetTotalCount(
            query.Status,
            query.FromDate,
            query.ToDate);

        var purchaseOrders = await _repository.GetAll(
            query.Status,
            query.FromDate,
            query.ToDate,
            skip,
            pageSize);

        var items = purchaseOrders
            .Select(Map)
            .ToList();

        return CreatePagedResponse(
            items,
            totalItems,
            currentPage,
            pageSize);
    }


    public async Task<PurchaseOrderResponseDto?> GetById(int id)
    {
        var purchaseOrder = await _repository.GetById(id);

        if (purchaseOrder == null)
            return null;


        return Map(purchaseOrder);
    }


    public async Task<PurchaseOrderResponseDto> Confirm(int id)
    {
        var purchaseOrder = await GetPurchaseOrderOrThrow(id);

        EnsurePendingStatus(
            purchaseOrder,
            "confirm");


        var inventories = new List<Inventory>();
        var stockTransactions = new List<StockTransaction>();

        foreach (var productGroup in purchaseOrder.PurchaseOrderItems.GroupBy(item => item.ProductId))
        {
            var inventory = await _inventoryRepository.GetByProductId(productGroup.Key);
            var totalQuantity = productGroup.Sum(item => item.Quantity);

            if (inventory == null)
            {
                inventory = new Inventory
                {
                    ProductId = productGroup.Key,
                    Quantity = totalQuantity
                };
            }
            else
            {
                inventory.Quantity += totalQuantity;
            }


            inventories.Add(inventory);
        }

        stockTransactions.AddRange(
            purchaseOrder.PurchaseOrderItems.Select(CreateStockTransaction));

        purchaseOrder.Status = ConfirmedStatus;

        await SavePurchaseOrderConfirmation(
            purchaseOrder,
            inventories,
            stockTransactions);

        var result = await _repository.GetById(id);

        return Map(result!);
    }


    public async Task<PurchaseOrderResponseDto> Cancel(int id)
    {
        var purchaseOrder = await GetPurchaseOrderOrThrow(id);

        EnsurePendingStatus(
            purchaseOrder,
            "cancel");


        purchaseOrder.Status = CancelledStatus;

        await _repository.Update(purchaseOrder);

        var result = await _repository.GetById(id);

        return Map(result!);
    }


    private async Task<PurchaseOrder> GetPurchaseOrderOrThrow(int id)
    {
        var purchaseOrder = await _repository.GetById(id);

        if (purchaseOrder == null)
            throw new Exception("Purchase order not found");


        return purchaseOrder;
    }


    private async Task EnsureSupplierExists(int supplierId)
    {
        var supplierExists = await _repository.SupplierExists(supplierId);

        if (!supplierExists)
            throw new Exception("Supplier not found");
    }


    private async Task EnsureValidItems(List<PurchaseOrderItemCreateDto> items)
    {
        if (items.Count == 0)
            throw new Exception("Purchase order must have at least one item");


        foreach (var item in items)
        {
            if (item.ProductId <= 0)
                throw new Exception("Product is required");


            var productExists = await _inventoryRepository.ProductExists(item.ProductId);

            if (!productExists)
                throw new Exception("Product not found");


            if (item.Quantity <= 0)
                throw new Exception("Quantity must be greater than 0");


            if (item.Price < 0)
                throw new Exception("UnitPrice must be greater than or equal to 0");
        }
    }


    private async Task SavePurchaseOrderConfirmation(
        PurchaseOrder purchaseOrder,
        List<Inventory> inventories,
        List<StockTransaction> stockTransactions)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            foreach (var inventory in inventories)
            {
                if (inventory.Id == 0)
                    await _inventoryRepository.Add(inventory);
                else
                    await _inventoryRepository.Update(inventory);
            }

            await _inventoryRepository.AddStockTransactions(stockTransactions);
            await _repository.Update(purchaseOrder);
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }


    private void EnsurePendingStatus(
        PurchaseOrder purchaseOrder,
        string action)
    {
        if (purchaseOrder.Status != PendingStatus)
            throw new Exception($"Purchase order must be pending to {action}");
    }


    private StockTransaction CreateStockTransaction(PurchaseOrderItem item)
    {
        return new StockTransaction
        {
            ProductId = item.ProductId,
            TransactionType = ImportTransactionType,
            Quantity = item.Quantity
        };
    }


    private static PagedResponse<PurchaseOrderResponseDto> CreatePagedResponse(
        List<PurchaseOrderResponseDto> items,
        int totalItems,
        int currentPage,
        int pageSize)
    {
        return new PagedResponse<PurchaseOrderResponseDto>
        {
            Items = items,
            TotalItems = totalItems,
            TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize),
            CurrentPage = currentPage,
            PageSize = pageSize
        };
    }


    private PurchaseOrderResponseDto Map(PurchaseOrder purchaseOrder)
    {
        var items = purchaseOrder.PurchaseOrderItems
            .Select(Map)
            .ToList();

        return new PurchaseOrderResponseDto
        {
            Id = purchaseOrder.Id,
            SupplierId = purchaseOrder.SupplierId,
            SupplierName = purchaseOrder.Supplier?.Name ?? string.Empty,
            OrderDate = purchaseOrder.OrderDate,
            Status = purchaseOrder.Status,
            TotalAmount = items.Sum(item => item.TotalPrice),
            Items = items
        };
    }


    private PurchaseOrderItemResponseDto Map(PurchaseOrderItem item)
    {
        return new PurchaseOrderItemResponseDto
        {
            Id = item.Id,
            ProductId = item.ProductId,
            ProductName = item.Product?.Name ?? string.Empty,
            Sku = item.Product?.Sku ?? string.Empty,
            Quantity = item.Quantity,
            Price = item.Price,
            TotalPrice = item.Quantity * item.Price
        };
    }
}
