using MiniERP.Api.Common;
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
        var phone = NormalizeOptional(dto.Phone);
        var email = NormalizeOptional(dto.Email);

        await EnsurePhoneIsUnique(phone);
        await EnsureEmailIsUnique(email);

        var supplier = new Supplier
        {
            Name = dto.Name,
            Email = email,
            Phone = phone,
            Address = NormalizeOptional(dto.Address),
            IsActive = true
        };

        await _repository.Add(supplier);

        return Map(supplier);
    }

    public async Task<PagedResponse<SupplierResponseDto>> GetAll(SupplierQueryDto? query = null)
    {
        query ??= new SupplierQueryDto();

        var currentPage = query.Page < PaginationDefaults.DefaultPage
            ? PaginationDefaults.DefaultPage
            : query.Page;
        var pageSize = query.Limit < 1
            ? PaginationDefaults.DefaultPageSize
            : Math.Min(query.Limit, PaginationDefaults.MaxPageSize);
        var skip = (currentPage - 1) * pageSize;

        var totalItems = await _repository.GetTotalCount(query.Search);
        var suppliers = await _repository.GetAll(
            query.Search,
            skip,
            pageSize);

        var items = suppliers
            .Select(Map)
            .ToList();

        return CreatePagedResponse(
            items,
            totalItems,
            currentPage,
            pageSize);
    }

    public async Task<SupplierResponseDto?> GetById(int id)
    {
        var supplier = await _repository.GetById(id);

        if (supplier == null)
        {
            return null;
        }

        return Map(supplier);
    }

    public async Task Update(int id, SupplierUpdateDto dto)
    {
        var supplier = await _repository.GetById(id);

        if (supplier == null)
        {
            throw new NotFoundException("Supplier not found");
        }

        var phone = NormalizeOptional(dto.Phone);
        var email = NormalizeOptional(dto.Email);

        await EnsurePhoneIsUniqueForUpdate(
            phone,
            id);
        await EnsureEmailIsUniqueForUpdate(
            email,
            id);

        supplier.Name = dto.Name;
        supplier.Email = email;
        supplier.Phone = phone;
        supplier.Address = NormalizeOptional(dto.Address);
        supplier.UpdatedAt = DateTime.UtcNow;

        await _repository.Update(supplier);
    }

    public async Task Delete(int id)
    {
        var supplier = await _repository.GetById(id);

        if (supplier == null)
        {
            throw new NotFoundException("Supplier not found");
        }

        if (HasPurchaseOrderHistory(supplier))
        {
            SoftDelete(supplier);

            await _repository.Update(supplier);

            return;
        }

        await _repository.Delete(supplier);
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
            throw new ConflictException("Supplier phone already exists");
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
            throw new ConflictException("Supplier email already exists");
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

        var exists = await _repository.ExistsPhoneForOtherSupplier(
            phone,
            id);

        if (exists)
        {
            throw new ConflictException("Supplier phone already exists");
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

        var exists = await _repository.ExistsEmailForOtherSupplier(
            email,
            id);

        if (exists)
        {
            throw new ConflictException("Supplier email already exists");
        }
    }

    private static bool HasPurchaseOrderHistory(Supplier supplier)
    {
        return supplier.PurchaseOrders.Any();
    }

    private static void SoftDelete(Supplier supplier)
    {
        var deletedAt = DateTime.UtcNow;

        supplier.IsActive = false;
        supplier.IsDeleted = true;
        supplier.DeletedAt = deletedAt;
        supplier.UpdatedAt = deletedAt;
    }

    private static PagedResponse<SupplierResponseDto> CreatePagedResponse(
        List<SupplierResponseDto> items,
        int totalItems,
        int currentPage,
        int pageSize)
    {
        return new PagedResponse<SupplierResponseDto>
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

    private static SupplierResponseDto Map(Supplier supplier)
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
