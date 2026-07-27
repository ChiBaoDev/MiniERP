namespace MiniERP.Api.DTOs.Customers;

public class CustomerQueryDto
{
    public string? Search { get; set; }

    public int Page { get; set; } = 1;

    public int Limit { get; set; } = 10;
}
