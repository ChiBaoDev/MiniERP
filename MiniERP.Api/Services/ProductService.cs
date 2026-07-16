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
            Price = dto.Price,
            CategoryId = dto.CategoryId,
            UnitId = dto.UnitId
        };


        await _repository.Add(product);


        return Map(product);
    }


    public async Task<List<ProductResponseDto>> GetAll()
    {
        var products = await _repository.GetAll();


        return products
            .Select(Map)
            .ToList();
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
        product.Price = dto.Price;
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


    private ProductResponseDto Map(Product product)
    {
        return new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Sku = product.Sku,
            Price = product.Price,
            CategoryId = product.CategoryId,
            UnitId = product.UnitId
        };
    }
}
