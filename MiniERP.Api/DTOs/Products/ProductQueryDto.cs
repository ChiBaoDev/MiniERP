namespace MiniERP.Api.DTOs.Products;

public class ProductQueryDto
{
    public string? Search { get; set; }

    public int? CategoryId { get; set; }

    public int Page { get; set; } = 1;

    public int Limit { get; set; } = 10;
}
