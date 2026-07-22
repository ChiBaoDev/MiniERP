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
            throw new Exception("Product SKU already exists");


        var categoryExists = await _repository.CategoryExists(dto.CategoryId);

        if (!categoryExists)
            throw new Exception("Category not found");


        var unitExists = await _repository.UnitExists(dto.UnitId);

        if (!unitExists)
            throw new Exception("Unit not found");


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

        var currentPage = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.Limit < 1 ? 10 : query.Limit;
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
            return null;


        return Map(product);
    }


    public async Task Update(int id, ProductUpdateDto dto)
    {
        var product = await _repository.GetById(id);


        if (product == null)
            throw new Exception("Product not found");


        var skuExists = await _repository.ExistsSkuForOtherProduct(dto.Sku, id);

        if (skuExists)
            throw new Exception("Product SKU already exists");


        var categoryExists = await _repository.CategoryExists(dto.CategoryId);

        if (!categoryExists)
            throw new Exception("Category not found");


        var unitExists = await _repository.UnitExists(dto.UnitId);

        if (!unitExists)
            throw new Exception("Unit not found");


        product.Name = dto.Name;
        product.Sku = dto.Sku;
        product.CostPrice = dto.CostPrice;
        product.SellingPrice = dto.SellingPrice;
        product.CategoryId = dto.CategoryId;
        product.UnitId = dto.UnitId;


        await _repository.Update(product);
    }


    public async Task Delete(int id)
    {
        var product = await _repository.GetById(id);


        if (product == null)
            throw new Exception("Product not found");


        await _repository.Delete(product);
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


    private ProductResponseDto Map(Product product)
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
