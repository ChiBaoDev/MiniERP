namespace MiniERP.Api.DTOs.Products;

public class ProductResponseDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Sku { get; set; } = string.Empty;

    public decimal CostPrice { get; set; }

    public decimal SellingPrice { get; set; }

    public int CategoryId { get; set; }

    public int UnitId { get; set; }

    public bool IsActive { get; set; }
}
