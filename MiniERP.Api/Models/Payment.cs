using System;

namespace MiniERP.Api.Models;

public partial class Payment
{
    public int Id { get; set; }

    public int SalesOrderId { get; set; }

    public decimal Amount { get; set; }

    public string? PaymentMethod { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string? Note { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual SalesOrder SalesOrder { get; set; } = null!;
}
