namespace MiniERP.Api.DTOs.Inventory;

public class StockTransactionQueryDto
{
    public int? ProductId { get; set; }

    public string? TransactionType { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public int Page { get; set; } = 1;

    public int Limit { get; set; } = 10;
}
