using MiniERP.Api.Common;
using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Data;
using MiniERP.Api.DTOs.PurchaseOrders;
using MiniERP.Api.Models;
using MiniERP.Api.Repositories;

namespace MiniERP.Api.Services;

public class PurchaseOrderService
{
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

        var items = await ValidateAndMergeItems(dto.Items);

        var purchaseOrder = new PurchaseOrder
        {
            SupplierId = dto.SupplierId,
            OrderDate = DateTime.UtcNow,
            Status = OrderStatuses.Pending,
            PurchaseOrderItems = items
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

        var currentPage = query.Page < PaginationDefaults.DefaultPage
            ? PaginationDefaults.DefaultPage
            : query.Page;
        var pageSize = query.Limit < 1
            ? PaginationDefaults.DefaultPageSize
            : Math.Min(query.Limit, PaginationDefaults.MaxPageSize);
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
        {
            return null;
        }

        return Map(purchaseOrder);
    }

    public async Task<PurchaseOrderResponseDto> Confirm(int id)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var purchaseOrder = await GetPurchaseOrderOrThrow(id);

            EnsurePendingStatus(
                purchaseOrder,
                "confirm");

            var confirmedAt = DateTime.UtcNow;
            var statusUpdated = await _repository.TryUpdateStatus(
                id,
                OrderStatuses.Pending,
                OrderStatuses.Confirmed,
                confirmedAt);

            if (!statusUpdated)
            {
                throw new ConflictException("Purchase order has already been processed");
            }

            var productGroups = purchaseOrder.PurchaseOrderItems
                .GroupBy(item => item.ProductId)
                .ToList();

            await EnsureProductsExist(productGroups.Select(group => group.Key));

            var stockTransactions = new List<StockTransaction>();

            foreach (var productGroup in productGroups)
            {
                var inventory = await _inventoryRepository.GetByProductIdForUpdate(productGroup.Key);
                var totalQuantity = productGroup.Sum(item => item.Quantity);
                var stockBefore = inventory?.Quantity ?? 0;
                var stockAfter = stockBefore + totalQuantity;

                if (inventory == null)
                {
                    inventory = new Inventory
                    {
                        ProductId = productGroup.Key,
                        Quantity = stockAfter,
                        CreatedAt = confirmedAt,
                        UpdatedAt = confirmedAt
                    };

                    _inventoryRepository.AddForSave(inventory);
                }
                else
                {
                    inventory.Quantity = stockAfter;
                    inventory.UpdatedAt = confirmedAt;

                    _inventoryRepository.UpdateForSave(inventory);
                }

                stockTransactions.Add(
                    CreateStockTransaction(
                        productGroup.Key,
                        id,
                        totalQuantity,
                        stockBefore,
                        stockAfter,
                        confirmedAt));
            }

            _inventoryRepository.AddStockTransactionsForSave(stockTransactions);

            await _inventoryRepository.SaveChanges();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            _context.ChangeTracker.Clear();

            throw;
        }

        _context.ChangeTracker.Clear();

        var result = await _repository.GetById(id);

        return Map(result!);
    }

    public async Task<PurchaseOrderResponseDto> Cancel(int id)
    {
        var purchaseOrder = await GetPurchaseOrderOrThrow(id);

        EnsurePendingStatus(
            purchaseOrder,
            "cancel");

        purchaseOrder.Status = OrderStatuses.Cancelled;
        purchaseOrder.UpdatedAt = DateTime.UtcNow;

        await _repository.Update(purchaseOrder);

        var result = await _repository.GetById(id);

        return Map(result!);
    }

    private async Task<PurchaseOrder> GetPurchaseOrderOrThrow(int id)
    {
        var purchaseOrder = await _repository.GetById(id);

        if (purchaseOrder == null)
        {
            throw new NotFoundException("Purchase order not found");
        }

        return purchaseOrder;
    }

    private async Task EnsureSupplierExists(int supplierId)
    {
        var supplierExists = await _repository.SupplierExists(supplierId);

        if (!supplierExists)
        {
            throw new NotFoundException("Supplier not found or inactive");
        }
    }

    private async Task<List<PurchaseOrderItemCreateDto>> ValidateAndMergeItems(
        List<PurchaseOrderItemCreateDto> items)
    {
        if (items.Count == 0)
        {
            throw new BadRequestException("Purchase order must have at least one item");
        }

        foreach (var item in items)
        {
            EnsureValidItem(item);
        }

        await EnsureProductsExist(items.Select(item => item.ProductId));

        return MergeDuplicateItems(items);
    }

    private async Task EnsureProductsExist(IEnumerable<int> productIds)
    {
        var distinctProductIds = productIds
            .Distinct()
            .ToList();

        var existingProductIds = await _repository.GetActiveProductIds(distinctProductIds);
        var missingProductIds = distinctProductIds
            .Except(existingProductIds)
            .ToList();

        if (missingProductIds.Count > 0)
        {
            throw new NotFoundException(
                $"Product(s) not found or inactive: {string.Join(", ", missingProductIds)}");
        }
    }

    private static void EnsureValidItem(PurchaseOrderItemCreateDto item)
    {
        if (item.ProductId <= 0)
        {
            throw new BadRequestException("Product is required");
        }

        if (item.Quantity <= 0)
        {
            throw new BadRequestException("Quantity must be greater than 0");
        }

        if (item.Price < 0)
        {
            throw new BadRequestException("UnitPrice must be greater than or equal to 0");
        }
    }

    private static List<PurchaseOrderItemCreateDto> MergeDuplicateItems(
        List<PurchaseOrderItemCreateDto> items)
    {
        return items
            .GroupBy(item => item.ProductId)
            .Select(group =>
            {
                var prices = group
                    .Select(item => item.Price)
                    .Distinct()
                    .ToList();

                if (prices.Count > 1)
                {
                    throw new BadRequestException(
                        $"Duplicate product {group.Key} must use the same purchase price");
                }

                return new PurchaseOrderItemCreateDto
                {
                    ProductId = group.Key,
                    Quantity = group.Sum(item => item.Quantity),
                    Price = prices[0]
                };
            })
            .ToList();
    }

    private static void EnsurePendingStatus(
        PurchaseOrder purchaseOrder,
        string action)
    {
        if (purchaseOrder.Status != OrderStatuses.Pending)
        {
            throw new ConflictException($"Purchase order must be pending to {action}");
        }
    }

    private static StockTransaction CreateStockTransaction(
        int productId,
        int purchaseOrderId,
        int quantity,
        int stockBefore,
        int stockAfter,
        DateTime createdAt)
    {
        return new StockTransaction
        {
            ProductId = productId,
            TransactionType = StockTransactionTypes.ImportStock,
            Quantity = quantity,
            ReferenceType = StockReferenceTypes.PurchaseOrder,
            ReferenceId = purchaseOrderId,
            StockBefore = stockBefore,
            StockAfter = stockAfter,
            Reason = $"Purchase order #{purchaseOrderId} confirmed",
            CreatedAt = createdAt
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

    private static PurchaseOrderResponseDto Map(PurchaseOrder purchaseOrder)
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

    private static PurchaseOrderItemResponseDto Map(PurchaseOrderItem item)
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
