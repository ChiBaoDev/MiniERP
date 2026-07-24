namespace MiniERP.Api.DTOs.SalesOrders;

public class SalesOrderResponseDto
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public DateTime? OrderDate { get; set; }

    public string Status { get; set; } = string.Empty;

    public string PaymentStatus { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public List<SalesOrderItemResponseDto> Items { get; set; } = new();
}
