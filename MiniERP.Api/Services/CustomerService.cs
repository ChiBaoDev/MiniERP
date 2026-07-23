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
        var phone = NormalizeOptional(dto.Phone);
        var email = NormalizeOptional(dto.Email);

        await EnsurePhoneIsUnique(phone);
        await EnsureEmailIsUnique(email);

        var customer = new Customer
        {
            Name = dto.Name,
            Email = email,
            Phone = phone,
            Address = NormalizeOptional(dto.Address),
            IsActive = true
        };

        await _repository.Add(customer);

        return Map(customer);
    }

    public async Task<PagedResponse<CustomerResponseDto>> GetAll(CustomerQueryDto? query = null)
    {
        query ??= new CustomerQueryDto();

        var currentPage = query.Page < PaginationDefaults.DefaultPage
            ? PaginationDefaults.DefaultPage
            : query.Page;
        var pageSize = query.Limit < 1
            ? PaginationDefaults.DefaultPageSize
            : Math.Min(query.Limit, PaginationDefaults.MaxPageSize);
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
        {
            return null;
        }

        return Map(customer);
    }

    public async Task Update(int id, CustomerUpdateDto dto)
    {
        var customer = await _repository.GetById(id);

        if (customer == null)
        {
            throw new NotFoundException("Customer not found");
        }

        var phone = NormalizeOptional(dto.Phone);
        var email = NormalizeOptional(dto.Email);

        await EnsurePhoneIsUniqueForUpdate(
            phone,
            id);
        await EnsureEmailIsUniqueForUpdate(
            email,
            id);

        customer.Name = dto.Name;
        customer.Email = email;
        customer.Phone = phone;
        customer.Address = NormalizeOptional(dto.Address);
        customer.UpdatedAt = DateTime.UtcNow;

        await _repository.Update(customer);
    }

    public async Task Delete(int id)
    {
        var customer = await _repository.GetById(id);

        if (customer == null)
        {
            throw new NotFoundException("Customer not found");
        }

        if (HasSalesOrderHistory(customer))
        {
            SoftDelete(customer);

            await _repository.Update(customer);

            return;
        }

        await _repository.Delete(customer);
    }

    private async Task EnsurePhoneIsUnique(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
        {
            return;
        }

        var exists = await _repository.ExistsPhone(phone);

        if (exists)
        {
            throw new ConflictException("Customer phone already exists");
        }
    }

    private async Task EnsureEmailIsUnique(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return;
        }

        var exists = await _repository.ExistsEmail(email);

        if (exists)
        {
            throw new ConflictException("Customer email already exists");
        }
    }

    private async Task EnsurePhoneIsUniqueForUpdate(
        string? phone,
        int id)
    {
        if (string.IsNullOrWhiteSpace(phone))
        {
            return;
        }

        var exists = await _repository.ExistsPhoneForOtherCustomer(
            phone,
            id);

        if (exists)
        {
            throw new ConflictException("Customer phone already exists");
        }
    }

    private async Task EnsureEmailIsUniqueForUpdate(
        string? email,
        int id)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return;
        }

        var exists = await _repository.ExistsEmailForOtherCustomer(
            email,
            id);

        if (exists)
        {
            throw new ConflictException("Customer email already exists");
        }
    }

    private static bool HasSalesOrderHistory(Customer customer)
    {
        return customer.SalesOrders.Any();
    }

    private static void SoftDelete(Customer customer)
    {
        var deletedAt = DateTime.UtcNow;

        customer.IsActive = false;
        customer.IsDeleted = true;
        customer.DeletedAt = deletedAt;
        customer.UpdatedAt = deletedAt;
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

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    private static CustomerResponseDto Map(Customer customer)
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
