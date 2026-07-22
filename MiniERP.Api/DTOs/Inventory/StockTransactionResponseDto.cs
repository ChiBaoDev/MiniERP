namespace MiniERP.Api.DTOs.Inventory;

public class StockTransactionResponseDto
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string Sku { get; set; } = string.Empty;

    public string TransactionType { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public string? ReferenceType { get; set; }

    public int? ReferenceId { get; set; }

    public int? StockBefore { get; set; }

    public int? StockAfter { get; set; }

    public string? Reason { get; set; }

    public string? Note { get; set; }

    public DateTime? CreatedAt { get; set; }
}
