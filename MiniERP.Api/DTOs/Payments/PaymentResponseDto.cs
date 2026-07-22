namespace MiniERP.Api.DTOs.Payments;

public class PaymentResponseDto
{
    public int Id { get; set; }

    public int SalesOrderId { get; set; }

    public decimal Amount { get; set; }

    public string? PaymentMethod { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string? Note { get; set; }

    public string PaymentStatus { get; set; } = string.Empty;
}
