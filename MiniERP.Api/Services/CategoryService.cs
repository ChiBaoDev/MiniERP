using MiniERP.Api.DTOs.Categories;
using MiniERP.Api.Models;
using MiniERP.Api.Repositories;

namespace MiniERP.Api.Services;

public class CategoryService
{
    private readonly CategoryRepository _repository;


    public CategoryService(CategoryRepository repository)
    {
        _repository = repository;
    }


    public async Task<CategoryResponseDto> Create(CategoryCreateDto dto)
    {
        var exists = await _repository.ExistsName(dto.Name);

        if (exists)
            throw new Exception("Category name already exists");


        var category = new Category
        {
            Name = dto.Name
        };


        await _repository.Add(category);


        return Map(category);
    }


    public async Task<List<CategoryResponseDto>> GetAll()
    {
        var categories = await _repository.GetAll();


        return categories
            .Select(Map)
            .ToList();
    }


    public async Task<CategoryResponseDto?> GetById(int id)
    {
        var category = await _repository.GetById(id);


        if (category == null)
            return null;


        return Map(category);
    }


    public async Task Update(int id, CategoryUpdateDto dto)
    {
        var category = await _repository.GetById(id);


        if (category == null)
            throw new Exception("Category not found");


        category.Name = dto.Name;


        await _repository.Update(category);
    }


    public async Task Delete(int id)
    {
        var category = await _repository.GetById(id);


        if (category == null)
            throw new Exception("Category not found");


        if (category.Products.Any())
        {
            throw new Exception(
                "Cannot delete category with existing products");
        }


        await _repository.Delete(category);
    }


    private CategoryResponseDto Map(Category category)
    {
        return new CategoryResponseDto
        {
            Id = category.Id,
            Name = category.Name
        };
    }
}
