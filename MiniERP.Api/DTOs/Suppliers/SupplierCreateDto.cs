namespace MiniERP.Api.DTOs.Suppliers;

public class SupplierCreateDto
{
    public string Name { get; set; } = string.Empty;


    public string? Email { get; set; }


    public string? Phone { get; set; }


    public string? Address { get; set; }
}
