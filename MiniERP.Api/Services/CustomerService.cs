using MiniERP.Api.DTOs.Customers;
using MiniERP.Api.Models;
using MiniERP.Api.Repositories;

namespace MiniERP.Api.Services;

public class CustomerService
{
    private readonly CustomerRepository _repository;


    public CustomerService(CustomerRepository repository)
    {
        _repository = repository;
    }


    public async Task<CustomerResponseDto> Create(CustomerCreateDto dto)
    {
        // Check phone trùng
        if (!string.IsNullOrEmpty(dto.Phone))
        {
            var exists = await _repository.ExistsPhone(dto.Phone);

            if (exists)
            {
                throw new Exception("Phone already exists");
            }
        }


        var customer = new Customer
        {
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone,
            Address = dto.Address
        };


        await _repository.Add(customer);


        return Map(customer);
    }



    public async Task<List<CustomerResponseDto>> GetAll()
    {
        var customers = await _repository.GetAll();


        return customers
            .Select(Map)
            .ToList();
    }



    public async Task<CustomerResponseDto?> GetById(int id)
    {
        var customer = await _repository.GetById(id);


        if (customer == null)
            return null;


        return Map(customer);
    }



    public async Task Update(int id, CustomerUpdateDto dto)
    {
        var customer = await _repository.GetById(id);


        if(customer == null)
            throw new Exception("Customer not found");


        customer.Name = dto.Name;
        customer.Email = dto.Email;
        customer.Phone = dto.Phone;
        customer.Address = dto.Address;


        await _repository.Update(customer);
    }



        public async Task Delete(int id)
        {
            var customer = await _repository.GetById(id);


            if(customer == null)
                throw new Exception("Customer not found");


            if(customer.SalesOrders.Any())
            {
                throw new Exception(
                    "Cannot delete customer with existing orders");
            }


            await _repository.Delete(customer);
        }


    private CustomerResponseDto Map(Customer customer)
    {
        return new CustomerResponseDto
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email,
            Phone = customer.Phone,
            Address = customer.Address
        };
    }
}