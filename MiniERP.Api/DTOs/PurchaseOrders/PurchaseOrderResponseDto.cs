namespace MiniERP.Api.DTOs.PurchaseOrders;

public class PurchaseOrderResponseDto
{
    public int Id { get; set; }

    public int SupplierId { get; set; }

    public string SupplierName { get; set; } = string.Empty;

    public DateTime? OrderDate { get; set; }

    public string Status { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public List<PurchaseOrderItemResponseDto> Items { get; set; } = new();
}
