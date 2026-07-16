namespace MiniERP.Api.DTOs.Products;

public class ProductCreateDto
{
    public string Name { get; set; } = string.Empty;

    public string Sku { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int CategoryId { get; set; }

    public int UnitId { get; set; }
}
