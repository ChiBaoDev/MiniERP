namespace MiniERP.Api.DTOs.PurchaseOrders;

public class PurchaseOrderCreateDto
{
    public int SupplierId { get; set; }

    public string Status { get; set; } = string.Empty;

    public List<PurchaseOrderItemCreateDto> Items { get; set; } = new();
}
