using MiniERP.Api.DTOs.Suppliers;
using MiniERP.Api.Models;
using MiniERP.Api.Repositories;

namespace MiniERP.Api.Services;

public class SupplierService
{
    private readonly SupplierRepository _repository;


    public SupplierService(SupplierRepository repository)
    {
        _repository = repository;
    }



    public async Task<SupplierResponseDto> Create(SupplierCreateDto dto)
    {
        if(!string.IsNullOrEmpty(dto.Phone))
        {
            var exists = await _repository.ExistsPhone(dto.Phone);

            if(exists)
                throw new Exception("Phone already exists");
        }


        var supplier = new Supplier
        {
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone,
            Address = dto.Address
        };


        await _repository.Add(supplier);


        return Map(supplier);
    }



    public async Task<List<SupplierResponseDto>> GetAll()
    {
        var suppliers = await _repository.GetAll();


        return suppliers
            .Select(Map)
            .ToList();
    }



    public async Task<SupplierResponseDto?> GetById(int id)
    {
        var supplier = await _repository.GetById(id);


        if(supplier == null)
            return null;


        return Map(supplier);
    }



    public async Task Update(int id, SupplierUpdateDto dto)
    {
        var supplier = await _repository.GetById(id);


        if(supplier == null)
            throw new Exception("Supplier not found");


        supplier.Name = dto.Name;
        supplier.Email = dto.Email;
        supplier.Phone = dto.Phone;
        supplier.Address = dto.Address;


        await _repository.Update(supplier);
    }



        public async Task Delete(int id)
    {
        var supplier = await _repository.GetById(id);


        if(supplier == null)
            throw new Exception("Supplier not found");


        if(supplier.PurchaseOrders.Any())
        {
            throw new Exception(
                "Cannot delete supplier with existing orders");
        }


        await _repository.Delete(supplier);
    }



    private SupplierResponseDto Map(Supplier supplier)
    {
        return new SupplierResponseDto
        {
            Id = supplier.Id,
            Name = supplier.Name,
            Email = supplier.Email,
            Phone = supplier.Phone,
            Address = supplier.Address
        };
    }
}