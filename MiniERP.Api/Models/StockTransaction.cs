using System;

namespace MiniERP.Api.Models;

public partial class StockTransaction
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string TransactionType { get; set; } = null!;

    public int Quantity { get; set; }

    public string? ReferenceType { get; set; }

    public int? ReferenceId { get; set; }

    public int? StockBefore { get; set; }

    public int? StockAfter { get; set; }

    public string? Reason { get; set; }

    public string? Note { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual Product Product { get; set; } = null!;
}
