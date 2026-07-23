namespace MiniERP.Api.DTOs.Suppliers;

public class SupplierQueryDto
{
    public string? Search { get; set; }

    public int Page { get; set; } = 1;

    public int Limit { get; set; } = 10;
}
