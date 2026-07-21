namespace MiniERP.Api.DTOs.SalesOrders;

public class SalesOrderCreateDto
{
    public int CustomerId { get; set; }

    public string Status { get; set; } = string.Empty;

    public List<SalesOrderItemCreateDto> Items { get; set; } = new();
}
