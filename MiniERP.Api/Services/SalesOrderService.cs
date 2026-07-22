using Microsoft.EntityFrameworkCore;
using MiniERP.Api.Common;
using MiniERP.Api.Data;
using MiniERP.Api.DTOs.SalesOrders;
using MiniERP.Api.Models;
using MiniERP.Api.Repositories;

namespace MiniERP.Api.Services;

public class SalesOrderService
{
    private const string PendingStatus = "Pending";
    private const string ConfirmedStatus = "Confirmed";
    private const string CancelledStatus = "Cancelled";
    private const string UnpaidPaymentStatus = "Unpaid";
    private const string ExportTransactionType = "EXPORT_STOCK";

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
            Status = PendingStatus,
            PaymentStatus = UnpaidPaymentStatus,
            SalesOrderItems = salesOrderItems
        };

        var createdSalesOrder = await _repository.Create(salesOrder);
        var result = await _repository.GetById(createdSalesOrder.Id);

        return Map(result!);
    }


    public async Task<PagedResponse<SalesOrderResponseDto>> GetAll(SalesOrderQueryDto? query = null)
    {
        query ??= new SalesOrderQueryDto();

        var currentPage = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.Limit < 1 ? 10 : query.Limit;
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
            return null;

        return Map(salesOrder);
    }


    public async Task<SalesOrderResponseDto> Confirm(int id)
    {
        var salesOrder = await GetSalesOrderOrThrow(id);

        EnsurePendingStatus(
            salesOrder,
            "confirm");

        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var inventories = new List<Inventory>();
            var stockTransactions = new List<StockTransaction>();

            foreach (var productGroup in salesOrder.SalesOrderItems.GroupBy(item => item.ProductId))
            {
                var inventory = await GetInventoryOrThrow(productGroup.Key);
                var totalQuantity = productGroup.Sum(item => item.Quantity);

                EnsureEnoughInventory(
                    inventory,
                    totalQuantity);

                inventory.Quantity -= totalQuantity;
                inventories.Add(inventory);
            }

            stockTransactions.AddRange(
                salesOrder.SalesOrderItems.Select(CreateStockTransaction));

            salesOrder.Status = ConfirmedStatus;

            await SaveSalesOrderConfirmation(
                salesOrder,
                inventories,
                stockTransactions);

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }

        var result = await _repository.GetById(id);

        return Map(result!);
    }


    public async Task<SalesOrderResponseDto> Cancel(int id)
    {
        var salesOrder = await GetSalesOrderOrThrow(id);

        EnsurePendingStatus(
            salesOrder,
            "cancel");

        salesOrder.Status = CancelledStatus;

        await _repository.Update(salesOrder);

        var result = await _repository.GetById(id);

        return Map(result!);
    }


    private async Task SaveSalesOrderConfirmation(
        SalesOrder salesOrder,
        List<Inventory> inventories,
        List<StockTransaction> stockTransactions)
    {
        foreach (var inventory in inventories)
        {
            await _inventoryRepository.Update(inventory);
        }

        await _inventoryRepository.AddStockTransactions(stockTransactions);
        await _repository.Update(salesOrder);
    }


    private async Task<SalesOrder> GetSalesOrderOrThrow(int id)
    {
        var salesOrder = await _repository.GetById(id);

        if (salesOrder == null)
            throw new Exception("Sales order not found");

        return salesOrder;
    }


    private async Task EnsureCustomerExists(int customerId)
    {
        var customerExists = await _repository.CustomerExists(customerId);

        if (!customerExists)
            throw new Exception("Customer not found");
    }


    private async Task<List<SalesOrderItem>> BuildSalesOrderItems(List<SalesOrderItemCreateDto> items)
    {
        if (items.Count == 0)
            throw new Exception("Sales order must have at least one item");

        foreach (var item in items)
        {
            if (item.ProductId <= 0)
                throw new Exception("Product is required");

            if (item.Quantity <= 0)
                throw new Exception("Quantity must be greater than 0");
        }

        var products = new Dictionary<int, Product>();

        foreach (var productGroup in items.GroupBy(item => item.ProductId))
        {
            var product = await GetProductOrThrow(productGroup.Key);

            EnsureProductIsActive(product);

            var inventory = await GetInventoryOrThrow(productGroup.Key);
            var totalQuantity = productGroup.Sum(item => item.Quantity);

            EnsureEnoughInventory(
                inventory,
                totalQuantity);

            products.Add(
                productGroup.Key,
                product);
        }

        return items
            .Select(item => new SalesOrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                Price = products[item.ProductId].SellingPrice
            })
            .ToList();
    }


    private async Task<Product> GetProductOrThrow(int productId)
    {
        var product = await _repository.GetProduct(productId);

        if (product == null)
            throw new Exception("Product not found");

        return product;
    }


    private async Task<Inventory> GetInventoryOrThrow(int productId)
    {
        var inventory = await _inventoryRepository.GetByProductId(productId);

        if (inventory == null)
            throw new Exception("Inventory not found");

        return inventory;
    }


    private void EnsureProductIsActive(Product product)
    {
        var activeProperty = product.GetType().GetProperty("IsActive")
            ?? product.GetType().GetProperty("Active");

        if (activeProperty == null)
            return;

        if (activeProperty.PropertyType == typeof(bool)
            && activeProperty.GetValue(product) is bool isActive
            && !isActive)
        {
            throw new Exception("Product is not active");
        }
    }


    private void EnsureEnoughInventory(
        Inventory inventory,
        int quantity)
    {
        if (inventory.Quantity < quantity)
            throw new Exception("Not enough inventory");
    }


    private void EnsurePendingStatus(
        SalesOrder salesOrder,
        string action)
    {
        if (salesOrder.Status != PendingStatus)
            throw new Exception($"Sales order must be pending to {action}");
    }


    private StockTransaction CreateStockTransaction(SalesOrderItem item)
    {
        return new StockTransaction
        {
            ProductId = item.ProductId,
            TransactionType = ExportTransactionType,
            Quantity = item.Quantity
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


    private SalesOrderResponseDto Map(SalesOrder salesOrder)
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


    private SalesOrderItemResponseDto Map(SalesOrderItem item)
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
