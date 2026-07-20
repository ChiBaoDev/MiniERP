namespace MiniERP.Api.DTOs.Payments;

public class PaymentCreateDto
{
    public int SalesOrderId { get; set; }

    public decimal Amount { get; set; }

    public string? PaymentMethod { get; set; }

    public string? Note { get; set; }
}
