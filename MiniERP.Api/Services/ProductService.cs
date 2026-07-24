using MiniERP.Api.Common;
using MiniERP.Api.DTOs.Products;
using MiniERP.Api.Models;
using MiniERP.Api.Repositories;

namespace MiniERP.Api.Services;

public class ProductService
{
    private readonly ProductRepository _repository;

    public ProductService(ProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProductResponseDto> Create(ProductCreateDto dto)
    {
        var skuExists = await _repository.ExistsSku(dto.Sku);

        if (skuExists)
        {
            throw new ConflictException("Product SKU already exists");
        }

        await EnsureCategoryCanBeUsed(dto.CategoryId);
        await EnsureUnitCanBeUsed(dto.UnitId);

        var product = new Product
        {
            Name = dto.Name,
            Sku = dto.Sku,
            CostPrice = dto.CostPrice,
            SellingPrice = dto.SellingPrice,
            CategoryId = dto.CategoryId,
            UnitId = dto.UnitId,
            IsActive = true
        };

        await _repository.Add(product);

        return Map(product);
    }

    public async Task<PagedResponse<ProductResponseDto>> GetAll(ProductQueryDto? query = null)
    {
        query ??= new ProductQueryDto();

        var currentPage = query.Page < PaginationDefaults.DefaultPage
            ? PaginationDefaults.DefaultPage
            : query.Page;
        var pageSize = query.Limit < 1
            ? PaginationDefaults.DefaultPageSize
            : Math.Min(query.Limit, PaginationDefaults.MaxPageSize);
        var skip = (currentPage - 1) * pageSize;

        var totalItems = await _repository.GetTotalCount(
            query.Search,
            query.CategoryId);

        var products = await _repository.GetAll(
            query.Search,
            query.CategoryId,
            skip,
            pageSize);

        var items = products
            .Select(Map)
            .ToList();

        return CreatePagedResponse(
            items,
            totalItems,
            currentPage,
            pageSize);
    }

    public async Task<ProductResponseDto?> GetById(int id)
    {
        var product = await _repository.GetById(id);

        if (product == null)
        {
            return null;
        }

        return Map(product);
    }

    public async Task Update(int id, ProductUpdateDto dto)
    {
        var product = await _repository.GetById(id);

        if (product == null)
        {
            throw new NotFoundException("Product not found");
        }

        var skuExists = await _repository.ExistsSkuForOtherProduct(
            dto.Sku,
            id);

        if (skuExists)
        {
            throw new ConflictException("Product SKU already exists");
        }

        await EnsureCategoryCanBeUsed(dto.CategoryId);
        await EnsureUnitCanBeUsed(dto.UnitId);

        product.Name = dto.Name;
        product.Sku = dto.Sku;
        product.CostPrice = dto.CostPrice;
        product.SellingPrice = dto.SellingPrice;
        product.CategoryId = dto.CategoryId;
        product.UnitId = dto.UnitId;
        product.UpdatedAt = DateTime.UtcNow;

        await _repository.Update(product);
    }

    public async Task Delete(int id)
    {
        var product = await _repository.GetById(id);

        if (product == null)
        {
            throw new NotFoundException("Product not found");
        }

        if (HasBusinessHistory(product))
        {
            SoftDelete(product);

            await _repository.Update(product);

            return;
        }

        await _repository.Delete(product);
    }

    private async Task EnsureCategoryCanBeUsed(int categoryId)
    {
        var categoryExists = await _repository.CategoryExists(categoryId);

        if (!categoryExists)
        {
            throw new NotFoundException("Category not found or inactive");
        }
    }

    private async Task EnsureUnitCanBeUsed(int unitId)
    {
        var unitExists = await _repository.UnitExists(unitId);

        if (!unitExists)
        {
            throw new NotFoundException("Unit not found or inactive");
        }
    }

    private static bool HasBusinessHistory(Product product)
    {
        return product.Inventory != null
            || product.PurchaseOrderItems.Any()
            || product.SalesOrderItems.Any()
            || product.StockTransactions.Any();
    }

    private static void SoftDelete(Product product)
    {
        var deletedAt = DateTime.UtcNow;

        product.IsActive = false;
        product.IsDeleted = true;
        product.DeletedAt = deletedAt;
        product.UpdatedAt = deletedAt;
    }

    private static PagedResponse<ProductResponseDto> CreatePagedResponse(
        List<ProductResponseDto> items,
        int totalItems,
        int currentPage,
        int pageSize)
    {
        return new PagedResponse<ProductResponseDto>
        {
            Items = items,
            TotalItems = totalItems,
            TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize),
            CurrentPage = currentPage,
            PageSize = pageSize
        };
    }

    private static ProductResponseDto Map(Product product)
    {
        return new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Sku = product.Sku,
            CostPrice = product.CostPrice,
            SellingPrice = product.SellingPrice,
            CategoryId = product.CategoryId,
            UnitId = product.UnitId,
            IsActive = product.IsActive
        };
    }
}
