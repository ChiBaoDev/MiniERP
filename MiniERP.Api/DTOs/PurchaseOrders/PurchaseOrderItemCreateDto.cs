namespace MiniERP.Api.DTOs.PurchaseOrders;

public class PurchaseOrderItemCreateDto
{
    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal Price { get; set; }
}
