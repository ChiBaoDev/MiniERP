using System;
using System.Collections.Generic;

namespace MiniERP.Api.Models;

public partial class Payment
{
    public int Id { get; set; }

    public int SalesOrderId { get; set; }

    public decimal Amount { get; set; }

    public string? PaymentMethod { get; set; }

    public DateTime? PaymentDate { get; set; }

    public virtual SalesOrder SalesOrder { get; set; } = null!;
}
