using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Common;
using MiniERP.Api.Data;
using MiniERP.Api.DTOs.SalesOrders;
using MiniERP.Api.Models;
using MiniERP.Api.Repositories;

namespace MiniERP.Api.Services;

public class SalesOrderService
{
    private readonly MiniErpDbContext _context;
    private readonly SalesOrderRepository _repository;
    private readonly InventoryRepository _inventoryRepository;

    public SalesOrderService(
        MiniErpDbContext context,
        SalesOrderRepository repository,
        InventoryRepository inventoryRepository)
    {
        _context = context;
        _repository = repository;
        _inventoryRepository = inventoryRepository;
    }

    public async Task<SalesOrderResponseDto> Create(SalesOrderCreateDto dto)
    {
        await EnsureCustomerExists(dto.CustomerId);

        var salesOrderItems = await BuildSalesOrderItems(dto.Items);

        var salesOrder = new SalesOrder
        {
            CustomerId = dto.CustomerId,
            OrderDate = DateTime.UtcNow,
            Status = OrderStatuses.Pending,
            PaymentStatus = PaymentStatuses.Unpaid,
            SalesOrderItems = salesOrderItems
        };

        var createdSalesOrder = await _repository.Create(salesOrder);
        var result = await _repository.GetById(createdSalesOrder.Id);

        return Map(result!);
    }

    public async Task<PagedResponse<SalesOrderResponseDto>> GetAll(SalesOrderQueryDto? query = null)
    {
        query ??= new SalesOrderQueryDto();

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

        var salesOrders = await _repository.GetAll(
            query.Status,
            query.FromDate,
            query.ToDate,
            skip,
            pageSize);

        var items = salesOrders
            .Select(Map)
            .ToList();

        return CreatePagedResponse(
            items,
            totalItems,
            currentPage,
            pageSize);
    }

    public async Task<SalesOrderResponseDto?> GetById(int id)
    {
        var salesOrder = await _repository.GetById(id);

        if (salesOrder == null)
        {
            return null;
        }

        return Map(salesOrder);
    }

    public async Task<SalesOrderResponseDto> Confirm(int id)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var salesOrder = await GetSalesOrderOrThrow(id);

            EnsurePendingStatus(
                salesOrder,
                "confirm");

            var confirmedAt = DateTime.UtcNow;
            var statusUpdated = await _repository.TryUpdateStatus(
                id,
                OrderStatuses.Pending,
                OrderStatuses.Confirmed,
                confirmedAt);

            if (!statusUpdated)
            {
                throw new ConflictException("Sales order has already been processed");
            }

            var productGroups = salesOrder.SalesOrderItems
                .GroupBy(item => item.ProductId)
                .ToList();

            await EnsureProductsExist(productGroups.Select(group => group.Key));

            var stockTransactions = new List<StockTransaction>();

            foreach (var productGroup in productGroups)
            {
                var inventory = await GetInventoryForUpdateOrThrow(productGroup.Key);
                var totalQuantity = productGroup.Sum(item => item.Quantity);
                var stockBefore = inventory.Quantity;
                var stockAfter = stockBefore - totalQuantity;

                EnsureEnoughInventory(
                    productGroup.Key,
                    stockBefore,
                    totalQuantity);

                inventory.Quantity = stockAfter;
                inventory.UpdatedAt = confirmedAt;

                _inventoryRepository.UpdateForSave(inventory);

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

    public async Task<SalesOrderResponseDto> Cancel(int id)
    {
        var salesOrder = await GetSalesOrderOrThrow(id);

        EnsurePendingStatus(
            salesOrder,
            "cancel");

        var cancelledAt = DateTime.UtcNow;
        var statusUpdated = await _repository.TryUpdateStatus(
            id,
            OrderStatuses.Pending,
            OrderStatuses.Cancelled,
            cancelledAt);

        if (!statusUpdated)
        {
            throw new ConflictException("Sales order has already been processed");
        }

        _context.ChangeTracker.Clear();

        var result = await _repository.GetById(id);

        return Map(result!);
    }

    private async Task<SalesOrder> GetSalesOrderOrThrow(int id)
    {
        var salesOrder = await _repository.GetById(id);

        if (salesOrder == null)
        {
            throw new NotFoundException("Sales order not found");
        }

        return salesOrder;
    }

    private async Task EnsureCustomerExists(int customerId)
    {
        var customerExists = await _repository.CustomerExists(customerId);

        if (!customerExists)
        {
            throw new NotFoundException("Customer not found or inactive");
        }
    }

    private async Task<List<SalesOrderItem>> BuildSalesOrderItems(List<SalesOrderItemCreateDto> items)
    {
        var mergedItems = MergeDuplicateItems(items);
        var productIds = mergedItems
            .Select(item => item.ProductId)
            .ToList();

        await EnsureProductsExist(productIds);

        var products = await _repository.GetActiveProducts(productIds);
        var productsById = products.ToDictionary(product => product.Id);
        var inventories = await _inventoryRepository.GetByProductIds(productIds);
        var inventoriesByProductId = inventories.ToDictionary(inventory => inventory.ProductId);

        foreach (var item in mergedItems)
        {
            if (!inventoriesByProductId.TryGetValue(item.ProductId, out var inventory))
            {
                throw new NotFoundException($"Inventory not found for product {item.ProductId}");
            }

            EnsureEnoughInventory(
                item.ProductId,
                inventory.Quantity,
                item.Quantity);
        }

        return mergedItems
            .Select(item => new SalesOrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                Price = productsById[item.ProductId].SellingPrice
            })
            .ToList();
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

    private async Task<Inventory> GetInventoryForUpdateOrThrow(int productId)
    {
        var inventory = await _inventoryRepository.GetByProductIdForUpdate(productId);

        if (inventory == null)
        {
            throw new NotFoundException($"Inventory not found for product {productId}");
        }

        return inventory;
    }

    private static List<SalesOrderItemCreateDto> MergeDuplicateItems(List<SalesOrderItemCreateDto> items)
    {
        if (items.Count == 0)
        {
            throw new BadRequestException("Sales order must have at least one item");
        }

        foreach (var item in items)
        {
            EnsureValidItem(item);
        }

        return items
            .GroupBy(item => item.ProductId)
            .Select(group => new SalesOrderItemCreateDto
            {
                ProductId = group.Key,
                Quantity = group.Sum(item => item.Quantity)
            })
            .ToList();
    }

    private static void EnsureValidItem(SalesOrderItemCreateDto item)
    {
        if (item.ProductId <= 0)
        {
            throw new BadRequestException("Product is required");
        }

        if (item.Quantity <= 0)
        {
            throw new BadRequestException("Quantity must be greater than 0");
        }
    }

    private static void EnsureEnoughInventory(
        int productId,
        int currentQuantity,
        int requiredQuantity)
    {
        if (currentQuantity < requiredQuantity)
        {
            throw new BadRequestException(
                $"Not enough inventory for product {productId}");
        }
    }

    private static void EnsurePendingStatus(
        SalesOrder salesOrder,
        string action)
    {
        if (salesOrder.Status != OrderStatuses.Pending)
        {
            throw new ConflictException($"Sales order must be pending to {action}");
        }
    }

    private static StockTransaction CreateStockTransaction(
        int productId,
        int salesOrderId,
        int quantity,
        int stockBefore,
        int stockAfter,
        DateTime createdAt)
    {
        return new StockTransaction
        {
            ProductId = productId,
            TransactionType = StockTransactionTypes.ExportStock,
            Quantity = quantity,
            ReferenceType = StockReferenceTypes.SalesOrder,
            ReferenceId = salesOrderId,
            StockBefore = stockBefore,
            StockAfter = stockAfter,
            Reason = $"Sales order #{salesOrderId} confirmed",
            CreatedAt = createdAt
        };
    }

    private static PagedResponse<SalesOrderResponseDto> CreatePagedResponse(
        List<SalesOrderResponseDto> items,
        int totalItems,
        int currentPage,
        int pageSize)
    {
        return new PagedResponse<SalesOrderResponseDto>
        {
            Items = items,
            TotalItems = totalItems,
            TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize),
            CurrentPage = currentPage,
            PageSize = pageSize
        };
    }

    private static SalesOrderResponseDto Map(SalesOrder salesOrder)
    {
        var items = salesOrder.SalesOrderItems
            .Select(Map)
            .ToList();

        return new SalesOrderResponseDto
        {
            Id = salesOrder.Id,
            CustomerId = salesOrder.CustomerId,
            CustomerName = salesOrder.Customer?.Name ?? string.Empty,
            OrderDate = salesOrder.OrderDate,
            Status = salesOrder.Status,
            PaymentStatus = salesOrder.PaymentStatus,
            TotalAmount = items.Sum(item => item.TotalPrice),
            Items = items
        };
    }

    private static SalesOrderItemResponseDto Map(SalesOrderItem item)
    {
        return new SalesOrderItemResponseDto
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
