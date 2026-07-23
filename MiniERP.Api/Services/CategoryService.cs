using MiniERP.Api.Common;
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
        {
            throw new ConflictException("Category name already exists");
        }

        var category = new Category
        {
            Name = dto.Name,
            IsActive = true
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
        {
            return null;
        }

        return Map(category);
    }

    public async Task Update(int id, CategoryUpdateDto dto)
    {
        var category = await _repository.GetById(id);

        if (category == null)
        {
            throw new NotFoundException("Category not found");
        }

        var exists = await _repository.ExistsNameForOtherCategory(
            dto.Name,
            id);

        if (exists)
        {
            throw new ConflictException("Category name already exists");
        }

        category.Name = dto.Name;
        category.UpdatedAt = DateTime.UtcNow;

        await _repository.Update(category);
    }

    public async Task Delete(int id)
    {
        var category = await _repository.GetById(id);

        if (category == null)
        {
            throw new NotFoundException("Category not found");
        }

        if (HasProductReferences(category))
        {
            SoftDelete(category);

            await _repository.Update(category);

            return;
        }

        await _repository.Delete(category);
    }

    private static bool HasProductReferences(Category category)
    {
        return category.Products.Any();
    }

    private static void SoftDelete(Category category)
    {
        var deletedAt = DateTime.UtcNow;

        category.IsActive = false;
        category.IsDeleted = true;
        category.DeletedAt = deletedAt;
        category.UpdatedAt = deletedAt;
    }

    private static CategoryResponseDto Map(Category category)
    {
        return new CategoryResponseDto
        {
            Id = category.Id,
            Name = category.Name
        };
    }
}
