namespace MiniERP.Api.DTOs.SalesOrders;

public class SalesOrderItemCreateDto
{
    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal Price { get; set; }
}
