namespace MiniERP.Api.DTOs.Inventory;

public class InventoryImportDto
{
    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public string? Reason { get; set; }

    public string? Note { get; set; }
}
