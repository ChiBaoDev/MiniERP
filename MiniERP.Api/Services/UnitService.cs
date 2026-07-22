using MiniERP.Api.Common;
using MiniERP.Api.DTOs.Units;
using MiniERP.Api.Models;
using MiniERP.Api.Repositories;

namespace MiniERP.Api.Services;

public class UnitService
{
    private readonly UnitRepository _repository;

    public UnitService(UnitRepository repository)
    {
        _repository = repository;
    }

    public async Task<UnitResponseDto> Create(UnitCreateDto dto)
    {
        var exists = await _repository.ExistsName(dto.Name);

        if (exists)
        {
            throw new ConflictException("Unit name already exists");
        }

        var unit = new Unit
        {
            Name = dto.Name,
            IsActive = true
        };

        await _repository.Add(unit);

        return Map(unit);
    }

    public async Task<List<UnitResponseDto>> GetAll()
    {
        var units = await _repository.GetAll();

        return units
            .Select(Map)
            .ToList();
    }

    public async Task<UnitResponseDto?> GetById(int id)
    {
        var unit = await _repository.GetById(id);

        if (unit == null)
        {
            return null;
        }

        return Map(unit);
    }

    public async Task Update(int id, UnitUpdateDto dto)
    {
        var unit = await _repository.GetById(id);

        if (unit == null)
        {
            throw new NotFoundException("Unit not found");
        }

        var exists = await _repository.ExistsNameForOtherUnit(
            dto.Name,
            id);

        if (exists)
        {
            throw new ConflictException("Unit name already exists");
        }

        unit.Name = dto.Name;
        unit.UpdatedAt = DateTime.UtcNow;

        await _repository.Update(unit);
    }

    public async Task Delete(int id)
    {
        var unit = await _repository.GetById(id);

        if (unit == null)
        {
            throw new NotFoundException("Unit not found");
        }

        if (HasProductReferences(unit))
        {
            SoftDelete(unit);

            await _repository.Update(unit);

            return;
        }

        await _repository.Delete(unit);
    }

    private static bool HasProductReferences(Unit unit)
    {
        return unit.Products.Any();
    }

    private static void SoftDelete(Unit unit)
    {
        var deletedAt = DateTime.UtcNow;

        unit.IsActive = false;
        unit.IsDeleted = true;
        unit.DeletedAt = deletedAt;
        unit.UpdatedAt = deletedAt;
    }

    private static UnitResponseDto Map(Unit unit)
    {
        return new UnitResponseDto
        {
            Id = unit.Id,
            Name = unit.Name
        };
    }
}
