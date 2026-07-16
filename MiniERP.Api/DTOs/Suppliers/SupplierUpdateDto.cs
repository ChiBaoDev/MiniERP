
using System.ComponentModel.DataAnnotations;


namespace MiniERP.Api.DTOs.Suppliers;

public class SupplierUpdateDto
{
    [Required]
    public string Name { get; set; } = string.Empty;


    [EmailAddress]
    public string? Email { get; set; }


    public string? Phone { get; set; }


    public string? Address { get; set; }
}