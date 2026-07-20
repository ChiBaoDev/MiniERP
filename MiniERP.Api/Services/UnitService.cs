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
            throw new Exception("Unit name already exists");


        var unit = new Unit
        {
            Name = dto.Name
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
            return null;


        return Map(unit);
    }


    public async Task Update(int id, UnitUpdateDto dto)
    {
        var unit = await _repository.GetById(id);


        if (unit == null)
            throw new Exception("Unit not found");


        unit.Name = dto.Name;


        await _repository.Update(unit);
    }


    public async Task Delete(int id)
    {
        var unit = await _repository.GetById(id);


        if (unit == null)
            throw new Exception("Unit not found");


        if (unit.Products.Any())
        {
            throw new Exception(
                "Cannot delete unit with existing products");
        }


        await _repository.Delete(unit);
    }


    private UnitResponseDto Map(Unit unit)
    {
        return new UnitResponseDto
        {
            Id = unit.Id,
            Name = unit.Name
        };
    }
}
