using MiniERP.Api.Common;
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



    public async Task<PagedResponse<CustomerResponseDto>> GetAll(CustomerQueryDto? query = null)
    {
        query ??= new CustomerQueryDto();

        var currentPage = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.Limit < 1 ? 10 : query.Limit;
        var skip = (currentPage - 1) * pageSize;

        var totalItems = await _repository.GetTotalCount(query.Search);
        var customers = await _repository.GetAll(
            query.Search,
            skip,
            pageSize);

        var items = customers
            .Select(Map)
            .ToList();

        return CreatePagedResponse(
            items,
            totalItems,
            currentPage,
            pageSize);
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


    private static PagedResponse<CustomerResponseDto> CreatePagedResponse(
        List<CustomerResponseDto> items,
        int totalItems,
        int currentPage,
        int pageSize)
    {
        return new PagedResponse<CustomerResponseDto>
        {
            Items = items,
            TotalItems = totalItems,
            TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize),
            CurrentPage = currentPage,
            PageSize = pageSize
        };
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